  import { Component, OnInit } from '@angular/core';
  import { editItem } from '../../interFaces/Item';
  import { CreateOrUpdateItemIngredinatDTOs,GetItemIngrediantDTOs } from '../../interFaces/Ingrediants';
  import { ItemService } from '../../services/item.service';
  import { CategoriesService } from '../../services/categories.service';
  import { IngrediantServices } from '../../services/ingrediants.service';
  import { ActivatedRoute, Router } from '@angular/router';
  import { FormsModule } from '@angular/forms';
  import { CommonModule } from '@angular/common';
  import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
  import { faSave, faTimes, faPlus, faTrash } from '@fortawesome/free-solid-svg-icons';
  import { category } from '../../interFaces/Categories';
  import { ingrediant } from '../../interFaces/Ingrediants';

  @Component({
    selector: 'app-item-form',
    standalone: true,
    imports: [FormsModule, CommonModule, FontAwesomeModule],
    templateUrl: './item-form.component.html',
    styleUrls: ['../shared/shared-css/shared-forms.css', './item-form.component.css']
  })
  export class ItemFormComponent implements OnInit {
    faSave = faSave;
    faTimes = faTimes;
    faPlus = faPlus;
    faTrash = faTrash;

    item: editItem = {
      name: null,
      description: null,
      price: null,
      category: null,
      image: null,
      ingrediantList: [],
      stock: null,
      isActive: null
    };

    isRequaired!: boolean;
    itemId: number | null = null;
    selectedImage: File | null = null;
    imagePreview: string | null = null;
    categories: category[] = [];

    // Ingredients management
    availableIngredients: ingrediant[] = [];
    ingredientQuantities: { [key: number]: number } = {};
    selectedIngredientId: number | null = null;
    selectedQuantity: number = 1;

    // For editing existing item
    existingIngredients: GetItemIngrediantDTOs[] = [];

    constructor(
      private itemService: ItemService,
      private categoriesService: CategoriesService,
      private ingrediantService: IngrediantServices,
      private route: ActivatedRoute,
      public router: Router
    ) {}

    ngOnInit(): void {
      this.itemId = Number(this.route.snapshot.paramMap.get('id'));
      this.isRequaired = this.itemId === 0;

      this.loadCategories();
      this.loadAvailableIngredients();

      if (this.itemId && this.itemId !== 0) {
        this.loadItemData(this.itemId);
      }
    }

    loadCategories(): void {
      this.categoriesService.getCategories().subscribe({
        next: (categories) => {
          this.categories = categories;
        },
        error: (err) => {
          console.error('Error loading categories:', err);
        }
      });
    }

    loadAvailableIngredients(): void {
      this.ingrediantService.GetIngediants().subscribe({
        next: (ingredients) => {
          this.availableIngredients = ingredients;
        },
        error: (err) => {
          console.error('Error loading ingredients:', err);
        }
      });
    }

    loadItemData(id: number): void {
      this.itemService.GetItemById(id).subscribe({
        next: (item: any) => {
          this.item = {
            name: item.name,
            description: item.description,
            price: item.price,
            category: item.category,
            image: item.image,
            ingrediantList: item.ingrediants || [],
            stock: item.stock,
            isActive: item.isActive
          };

          // Load existing ingredients for display
          if (item.ingrediants && item.ingrediants.length > 0) {
            this.existingIngredients = item.ingrediants;
            // Pre-populate the ingredient list in DTO format
            this.item.ingrediantList = item.ingrediants.map((ing: any) => ({
              ingrediantId: ing.ingrediantId,
              requiredQuanttiy: ing.requiredQuanttiy
            }));

            // Set quantities for display
            this.item.ingrediantList.forEach(ing => {
              this.ingredientQuantities[ing.ingrediantId] = ing.requiredQuanttiy;
            });
          }

          // Set image preview if exists
          if (item.image) {
            this.imagePreview = item.image;
          }
        },
        error: (err) => {
          console.error('Error loading item:', err);
        }
      });
    }

    onImageSelected(event: any): void {
      const file = event.target.files[0];
      if (file) {
        this.selectedImage = file;
        const reader = new FileReader();
        reader.onload = (e) => {
          this.imagePreview = e.target?.result as string;
        };
        reader.readAsDataURL(file);
      }
    }

    removeImage(): void {
      this.selectedImage = null;
      this.imagePreview = null;
    }

    // Add ingredient to the list
    addIngredient(): void {
      if (!this.selectedIngredientId || this.selectedQuantity <= 0) {
        return;
      }

      const ingredient = this.availableIngredients.find(i => i.id === this.selectedIngredientId);
      if (!ingredient) return;

      // Check if ingredient already added
      const existing = this.item.ingrediantList.find(i => i.ingrediantId === this.selectedIngredientId);
      if (existing) {
        alert('This ingredient is already added!');
        return;
      }

      this.item.ingrediantList.push({
        ingrediantId: this.selectedIngredientId,
        requiredQuanttiy: this.selectedQuantity
      });

      this.ingredientQuantities[this.selectedIngredientId] = this.selectedQuantity;

      // Reset selection
      this.selectedIngredientId = null;
      this.selectedQuantity = 1;
    }

    // Remove ingredient from the list
    removeIngredient(ingrediantId: number): void {
      this.item.ingrediantList = this.item.ingrediantList.filter(i => i.ingrediantId !== ingrediantId);
      delete this.ingredientQuantities[ingrediantId];
    }

    // Update quantity for an existing ingredient
    updateQuantity(ingrediantId: number, quantity: number): void {
      const ingredient = this.item.ingrediantList.find(i => i.ingrediantId === ingrediantId);
      if (ingredient) {
        ingredient.requiredQuanttiy = quantity;
        this.ingredientQuantities[ingrediantId] = quantity;
      }
    }

    // Get ingredient name by ID
    getIngredientName(ingrediantId: number): string {
      const ingredient = this.availableIngredients.find(i => i.id === ingrediantId);
      return ingredient ? ingredient.name : 'Unknown';
    }

    // Check if form is valid
    isFormValid(): boolean {
      if (this.isRequaired) {
        return !!(this.item.name &&
                  this.item.description &&
                  this.item.price &&
                  this.item.category &&
                  this.item.stock !== null &&
                  this.item.isActive !== null &&
                  this.item.ingrediantList.length > 0);
      }
      return true;
    }

    UpdateItem(): void {
      if (!this.isFormValid()) {
        return;
      }

      const formData = new FormData();

      // Add image if selected
      if (this.selectedImage) {
        formData.append('image', this.selectedImage);
      }

      // Add basic fields
      if (this.item.name) formData.append('name', this.item.name);
      if (this.item.description) formData.append('description', this.item.description);
      if (this.item.price) formData.append('price', this.item.price.toString());
      if (this.item.category) formData.append('category', this.item.category);
      if (this.item.stock !== null) formData.append('stock', this.item.stock.toString());
      if (this.item.isActive !== null) formData.append('isActive', this.item.isActive.toString());

      // Add ingredients as JSON string (or as nested fields)
      const ingredientsDto = this.item.ingrediantList.map(ing => ({
        ingrediantId: ing.ingrediantId,
        requiredQuanttiy: ing.requiredQuanttiy
      }));

      this.item.ingrediantList.forEach((ing, index) => {
        formData.append(`ingrediantList[${index}].ingrediantId`, ing.ingrediantId.toString());
        formData.append(`ingrediantList[${index}].requiredQuanttiy`, ing.requiredQuanttiy.toString());
      });

      if (this.itemId === 0) {
        this.itemService.AddItem(formData).subscribe({
          next: () => this.router.navigate(['/AdminNavigation/Items']),
          error: (err) => {
            console.error('Error adding item:', err);
            alert('Error adding item. Please check the console.');
          }
        });
      } else {
        this.itemService.UpdateItem(formData, this.itemId!).subscribe({
          next: () => this.router.navigate(['/AdminNavigation/Items']),
          error: (err) => {
            console.error('Error updating item:', err);
            alert('Error updating item. Please check the console.');
          }
        });
      }
    }
  }
