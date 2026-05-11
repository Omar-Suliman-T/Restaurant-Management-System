import { Component, OnInit } from '@angular/core';
import { ItemService } from '../../services/item.service';
import { item } from '../../interFaces/Item';
import { GetItemIngrediantDTOs } from '../../interFaces/Ingrediants';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { CategoriesService } from '../../services/categories.service';
import { category } from '../../interFaces/Categories';
import { ConfirmDialogComponent } from "../shared/confirm-dialog/confirm-dialog.component";
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faPlusCircle, faEdit, faTrashAlt, faCamera, faEye } from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-item',
  standalone: true,
  imports: [CommonModule, RouterModule, ConfirmDialogComponent, FontAwesomeModule],
  templateUrl: './item.component.html',
  styleUrls: ['../shared/shared-css/shared-table.component.css', './item.component.css']
})
export class ItemComponent implements OnInit {
  faPlusCircle = faPlusCircle;
  faEdit = faEdit;
  faTrashAlt = faTrashAlt;
  faCamera = faCamera;
  faEye = faEye;

  Items: item[] = [];
  categories: category[] = [];
  showConfirm: boolean = false;
  itemId: number = 0;

  // Loading states
  isLoadingItems: boolean = true;
  isLoadingCategories: boolean = true;
  errorMessage: string = '';
  categoryErrorMessage: string = '';

  // Modal properties
  showDetailsModal: boolean = false;
  selectedItem: item | null = null;
  selectedItemIngredients: GetItemIngrediantDTOs[] = [];

  constructor(
    private ItemServices: ItemService,
    private categoryServices: CategoriesService
  ) {}

  ngOnInit(): void {
    this.loadCategories();
    this.loadItems();
  }

  loadCategories(): void {
    this.isLoadingCategories = true;
    this.categoryErrorMessage = '';

    this.categoryServices.getCategories().subscribe({
      next: (response) => {
        this.categories = response;
        this.isLoadingCategories = false;
      },
      error: (error) => {
        console.log(error);
        this.categoryErrorMessage = 'Failed to load categories. Please refresh the page.';
        this.isLoadingCategories = false;
      }
    });
  }

  loadItems(): void {
    this.isLoadingItems = true;
    this.errorMessage = '';

    this.ItemServices.GetItems().subscribe({
      next: (theItems) => {
        this.Items = theItems;
        console.log('items:', theItems);
        this.isLoadingItems = false;
      },
      error: (err) => {
        console.log(err);
        this.errorMessage = 'Failed to load items. Please try again later.';
        this.isLoadingItems = false;
      }
    });
  }

  DeleteItem(Id: number): void {
    this.ItemServices.DeleteItem(Id).subscribe({
      next: (response) => {
        this.Items = this.Items.filter(item => item.id != Id);
      },
      error: (err) => {
        console.log(err);
        this.errorMessage = 'Failed to delete item. Please try again.';
        setTimeout(() => {
          this.errorMessage = '';
        }, 3000);
      }
    });
  }

  onConfirm(confirmed: boolean): void {
    this.showConfirm = false;
    if (confirmed) {
      this.DeleteItem(this.itemId);
    }
  }

  // Open details modal
  showItemDetails(item: item): void {
    this.selectedItem = item;
    this.selectedItemIngredients = [...(item.ingrediants || [])];
    this.showDetailsModal = true;
  }

  // Close modal
  closeModal(): void {
    this.showDetailsModal = false;
    this.selectedItem = null;
    this.selectedItemIngredients = [];
  }

  // Get status class for ingredient expiry
  getExpiryStatusClass(expiryDate: Date): string {
    const today = new Date();
    const expiry = new Date(expiryDate);
    const daysUntilExpiry = Math.ceil((expiry.getTime() - today.getTime()) / (1000 * 3600 * 24));

    if (daysUntilExpiry < 0) return 'expired';
    if (daysUntilExpiry <= 3) return 'expiring-soon';
    return 'fresh';
  }

  // Get status text for ingredient expiry
  getExpiryStatusText(expiryDate: Date): string {
    const today = new Date();
    const expiry = new Date(expiryDate);
    const daysUntilExpiry = Math.ceil((expiry.getTime() - today.getTime()) / (1000 * 3600 * 24));

    if (daysUntilExpiry < 0) return 'Expired';
    if (daysUntilExpiry === 0) return 'Expires today';
    if (daysUntilExpiry === 1) return 'Expires tomorrow';
    if (daysUntilExpiry <= 3) return `Expires in ${daysUntilExpiry} days`;
    return `${daysUntilExpiry} days left`;
  }

  // Check if stock is low
  isStockLow(availableQuantity: number): boolean {
    return availableQuantity <= 10;
  }

  // Retry loading items
  retryLoadItems(): void {
    this.loadItems();
  }
}
