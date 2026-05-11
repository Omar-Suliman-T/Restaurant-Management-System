import { Component, OnInit } from '@angular/core';
import { MealService } from '../../services/meal.service';
import { meal } from '../../interFaces/Meals';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { CategoriesService } from '../../services/categories.service';
import { category } from '../../interFaces/Categories';
import { ConfirmDialogComponent } from "../shared/confirm-dialog/confirm-dialog.component";
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faPlusCircle, faEdit, faTrashAlt, faCamera, faInfoCircle } from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-meal',
  standalone: true,
  imports: [CommonModule, RouterModule, ConfirmDialogComponent, FontAwesomeModule],
  templateUrl: './meal.component.html',
  styleUrls: ['../shared/shared-css/shared-table.component.css', './meal.component.css']
})
export class MealComponent implements OnInit {
  faPlusCircle = faPlusCircle;
  faEdit = faEdit;
  faTrashAlt = faTrashAlt;
  faCamera = faCamera;
  faInfoCircle = faInfoCircle;

  Meals: meal[] = [];
  categories: category[] = [];
  showConfirm: boolean = false;
  mealId: number = 0;

  // Loading states
  isLoadingMeals: boolean = true;
  isLoadingCategories: boolean = true;
  errorMessage: string = '';
  categoryErrorMessage: string = '';

  constructor(
    private MealServices: MealService,
    private categoryServices: CategoriesService
  ) {}

  ngOnInit(): void {
    this.loadCategories();
    this.loadMeals();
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

  loadMeals(): void {
    this.isLoadingMeals = true;
    this.errorMessage = '';

    this.MealServices.GetMeals().subscribe({
      next: (theMeals) => {
        this.Meals = theMeals;
        this.isLoadingMeals = false;
      },
      error: (err) => {
        console.log(err);
        this.errorMessage = 'Failed to load meals. Please try again later.';
        this.isLoadingMeals = false;
      }
    });
  }

  DeleteMeal(Id: number): void {
    this.MealServices.DeleteMeal(Id).subscribe({
      next: (response) => {
        this.Meals = this.Meals.filter(meal => meal.id != Id);
      },
      error: (err) => {
        console.log(err);
        this.errorMessage = 'Failed to delete meal. Please try again.';
        setTimeout(() => {
          this.errorMessage = '';
        }, 3000);
      }
    });
  }

  onConfirm(confirmed: boolean): void {
    this.showConfirm = false;
    if (confirmed) {
      this.DeleteMeal(this.mealId);
    }
  }

  // Retry loading meals
  retryLoadMeals(): void {
    this.loadMeals();
  }
}
