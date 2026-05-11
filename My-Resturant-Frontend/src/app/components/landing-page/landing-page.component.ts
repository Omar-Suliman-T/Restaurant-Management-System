import { Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ItemService } from '../../services/item.service';
import { item } from '../../interFaces/Item';

@Component({
  selector: 'app-landing-page',
  standalone: true,
  imports: [RouterModule, CommonModule],
  templateUrl: './landing-page.component.html',
  styleUrls: ['./landing-page.component.css']
})
export class LandingPageComponent implements OnInit {

  constructor(private itemServices: ItemService) {}

  ngOnInit(): void {
    this.loadPopularDishes();
  }

  currentYear = new Date().getFullYear();
  isLoading: boolean = true;
  errorMessage: string = '';

  features = [
    {
      icon: 'fas fa-mobile-alt',
      title: 'Easy Online Ordering',
      description: 'Browse our menu and place orders from anywhere, anytime with just a few clicks'
    },
    {
      icon: 'fas fa-tachometer-alt',
      title: 'Fast Delivery',
      description: 'Get your favorite meals delivered hot and fresh right to your doorstep'
    },
    {
      icon: 'fas fa-tags',
      title: 'Exclusive Discounts',
      description: 'Enjoy special offers, loyalty rewards, and seasonal promotions'
    },
    {
      icon: 'fas fa-calendar-check',
      title: 'Table Reservations',
      description: 'Book your table in advance and skip the waiting lines'
    },
    {
      icon: 'fas fa-chart-line',
      title: 'Order Tracking',
      description: 'Track your order in real-time from kitchen to delivery'
    },
    {
      icon: 'fas fa-heart',
      title: 'Favorites Menu',
      description: 'Save your favorite dishes and reorder with one click'
    }
  ];

  menuCategories = [
    { name: 'Appetizers', icon: 'fas fa-carrot', count: 15 },
    { name: 'Main Course', icon: 'fas fa-utensils', count: 25 },
    { name: 'Desserts', icon: 'fas fa-ice-cream', count: 12 },
    { name: 'Beverages', icon: 'fas fa-coffee', count: 18 }
  ];

  stats = [
    { value: '10,000+', label: 'Happy Customers' },
    { value: '50+', label: 'Delicious Dishes' },
    { value: '30 min', label: 'Average Delivery' },
    { value: '4.9', label: 'Customer Rating' }
  ];

  testimonials = [
    {
      name: 'Layla Hassan',
      content: 'The best restaurant experience! Food is always fresh and delivery is super fast. Love their loyalty program!',
      rating: 5,
      image: 'https://www.rmaziaty.com/wp-content/uploads/2018/04/hijab-images-rmaziaty-07.jpg'
    },
    {
      name: 'Omar Farouk',
      content: 'Amazing variety of dishes. The online ordering system is so easy to use. Highly recommended!',
      rating: 5,
      image: 'https://images.pexels.com/photos/2379004/pexels-photo-2379004.jpeg?w=150&h=150&fit=crop&crop=face'
    },
    {
      name: 'Nadia Khalil',
      content: 'Great atmosphere for dine-in and excellent takeaway service. Their desserts are to die for!',
      rating: 5,
      image: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTxQSTO5ckhmCsqY-mCpnbkOfiloLmtYatgIw&s'
    }
  ];

  popularDishes: item[] = [];

  // Fallback dishes in case API fails
  fallbackDishes: item[] = [
    {
      id: 0,
      name: 'Margherita Pizza',
      price: 12.99,
      image: 'https://images.unsplash.com/photo-1604382355076-af4b0eb60143?w=400&h=300&fit=crop',
      description: 'Classic pizza with tomatoes, mozzarella, and basil',
      category: 'Main Course',
      isActive: true,
      ingrediants: [],
      stock: 100,
      modificationDate: new Date()
    },
    {
      id: 0,
      name: 'Caesar Salad',
      price: 8.99,
      image: 'https://images.unsplash.com/photo-1550304943-4f24f54dd8df?w=400&h=300&fit=crop',
      description: 'Fresh romaine lettuce with Caesar dressing and croutons',
      category: 'Appetizers',
      isActive: true,
      ingrediants: [],
      stock: 100,
      modificationDate: new Date()
    },
    {
      id: 0,
      name: 'Chocolate Lava Cake',
      price: 6.99,
      image: 'https://images.unsplash.com/photo-1624353365286-0f1154f12d6d?w=400&h=300&fit=crop',
      description: 'Warm chocolate cake with molten center',
      category: 'Desserts',
      isActive: true,
      ingrediants: [],
      stock: 100,
      modificationDate: new Date()
    }
  ];

  loadPopularDishes(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.itemServices.GetMostPopularItems().subscribe({
      next: (items) => {
        if (items && items.length > 0) {
          this.popularDishes = items;
        } else {
          // Use fallback dishes if API returns empty
          this.popularDishes = this.fallbackDishes;
        }
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error loading popular dishes:', err);
        this.errorMessage = 'Unable to load popular dishes at the moment. Please try again later.';
        this.popularDishes = this.fallbackDishes;
        this.isLoading = false;
      }
    });
  }

  scrollToFeatures() {
    const element = document.getElementById('features');
    element?.scrollIntoView({ behavior: 'smooth' });
  }

  scrollToMenu() {
    const element = document.getElementById('menu');
    element?.scrollIntoView({ behavior: 'smooth' });
  }
}
