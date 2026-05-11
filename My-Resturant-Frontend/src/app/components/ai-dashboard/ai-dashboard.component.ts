import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { trigger, transition, style, animate } from '@angular/animations';
import { AiDashboardService } from '../../services/ai.service';
import { MissedReservationPrediction } from '../../interFaces/Reservation';

// Interfaces based on backend DTOs
interface PricingItem {
  name: string;
  suggestedPrice?: number;
}

@Component({
  selector: 'app-ai-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './ai-dashboard.component.html',
  styleUrls: ['./ai-dasboard.component.css'],
  animations: [
    trigger('fadeInUp', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(20px)' }),
        animate('0.5s ease', style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ]),
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('0.3s ease', style({ opacity: 1 }))
      ])
    ]),
    trigger('slideIn', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateX(-20px)' }),
        animate('0.3s ease', style({ opacity: 1, transform: 'translateX(0)' }))
      ])
    ]),
    trigger('slideInDown', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(-30px)' }),
        animate('0.3s ease', style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ]),
    trigger('cardHover', [
      transition(':enter', [
        style({ opacity: 0, transform: 'scale(0.95)' }),
        animate('0.3s ease', style({ opacity: 1, transform: 'scale(1)' }))
      ])
    ])
  ]
})
export class AiDashboardComponent implements OnInit {
  // Data properties
  expiringIngredientsSuggestions: string[] = [];
  demandPredictions: string[] = [];
  pricingSuggestions: string[] = [];
  suggestedPricingItems: PricingItem[] = [];
  missedReservations: MissedReservationPrediction[] = [];

  // Loading states
  isLoadingExpiring: boolean = false;
  isLoadingDemand: boolean = false;
  isLoadingPricing: boolean = false;
  isLoadingReservations: boolean = false;
  isSendingRecommendations: boolean = false;

  // UI states
  activeCard: string = '';
  lastUpdated: Date = new Date();
  expandedSections: { [key: string]: boolean } = {
    expiring: true,
    demand: true,
    pricing: true,
    reservations: true
  };

  // Recommendation email
  lastEmailSent: Date | null = null;

  // Summary stats
  totalExpiringItems: number = 0;
  totalDemandPredictions: number = 0;
  totalPricingSuggestions: number = 0;
  highRiskReservations: number = 0;
  mediumRiskReservations: number = 0;

  // Flag to track if this is first load
  private isFirstLoad: boolean = true;

  // Notification properties
  showNotification: boolean = false;
  notificationMessage: string = "";
  notificationType: string = "error";
  notificationIcon: string = "fas fa-exclamation-circle";

  constructor(private aiService: AiDashboardService) {}

  ngOnInit(): void {
    this.loadAllData();
  }

  loadAllData(): void {
    //  Only show loading spinner on first load
     if (this.isFirstLoad) {
       this.isLoadingExpiring = true;
       this.isLoadingDemand = true;
       this.isLoadingPricing = true;
       this.isLoadingReservations = true;
     }

    this.loadExpiringIngredients();
    this.loadDemandPrediction();
    this.loadPricingSuggestions();
    this.loadMissedReservationsPrediction();

     this.isFirstLoad = false;
  }

  refreshAllData(): void {
    // Force refresh all data from API
    this.isLoadingExpiring = true;
    this.isLoadingDemand = true;
    this.isLoadingPricing = true;
    this.isLoadingReservations = true;

    this.loadExpiringIngredients(true);
    this.loadDemandPrediction(true);
    this.loadPricingSuggestions(true);
    this.loadMissedReservationsPrediction(true);
    this.lastUpdated = new Date();
    this.showNotificationMessage('AI Dashboard data refreshed successfully', 'success');
  }

  // Load expiring ingredients
  loadExpiringIngredients(forceRefresh: boolean = false): void {
    this.aiService.getExpiringIngredients(forceRefresh).subscribe({
      next: (response: string[]) => {
        this.expiringIngredientsSuggestions = response;
        this.totalExpiringItems = response.length;
        this.isLoadingExpiring = false;
      },
      error: (error) => {
        console.error('Error loading expiring ingredients:', error);
        this.showNotificationMessage('Error loading expiring ingredients', 'error');
        this.isLoadingExpiring = false;
      }
    });
  }

  // Load demand prediction
  loadDemandPrediction(forceRefresh: boolean = false): void {
    this.aiService.getDemandPrediction(forceRefresh).subscribe({
      next: (response: string[]) => {
        this.demandPredictions = response;
        this.totalDemandPredictions = response.length;
        this.isLoadingDemand = false;
      },
      error: (error) => {
        console.error('Error loading demand prediction:', error);
        this.showNotificationMessage('Error loading demand prediction', 'error');
        this.isLoadingDemand = false;
      }
    });
  }

  // Load pricing suggestions
  loadPricingSuggestions(forceRefresh: boolean = false): void {
    this.aiService.getPricingSuggestions(forceRefresh).subscribe({
      next: (response: string[]) => {
        this.pricingSuggestions = response;
        this.totalPricingSuggestions = response.length;
        this.parsePricingSuggestions(response);
        this.isLoadingPricing = false;
      },
      error: (error) => {
        console.error('Error loading pricing suggestions:', error);
        this.showNotificationMessage('Error loading pricing suggestions', 'error');
        this.isLoadingPricing = false;
      }
    });
  }

  private parsePricingSuggestions(suggestions: string[]): void {
    const items: PricingItem[] = [];

    for (const suggestion of suggestions) {
      const priceMatch = suggestion.match(/([^:]+):\s*\$?(\d+(?:\.\d{2})?)/i);
      if (priceMatch) {
        items.push({
          name: priceMatch[1].trim(),
          suggestedPrice: parseFloat(priceMatch[2])
        });
      }
    }

    this.suggestedPricingItems = items;
  }

  // Load missed reservations prediction
  loadMissedReservationsPrediction(forceRefresh: boolean = true): void {
    this.aiService.getMissedReservationsPrediction(forceRefresh).subscribe({
      next: (response: MissedReservationPrediction[]) => {
        this.missedReservations = response;
        this.calculateRiskStats();
        this.isLoadingReservations = false;
      },
      error: (error) => {
        console.error('Error loading missed reservations prediction:', error);
        this.showNotificationMessage('Error loading missed reservations prediction', 'error');
        this.isLoadingReservations = false;
      }
    });
  }

  private calculateRiskStats(): void {
    this.highRiskReservations = this.missedReservations.filter(
      r => r.riskPercentage >= 70
    ).length;

    this.mediumRiskReservations = this.missedReservations.filter(
      r => r.riskPercentage >= 40 && r.riskPercentage < 70
    ).length;
  }

  // Send recommendation emails
  sendRecommendationEmails(): void {
    this.isSendingRecommendations = true;

    this.aiService.sendRecommendationEmails().subscribe({
      next: (response: string) => {
        this.lastEmailSent = new Date();
        this.showNotificationMessage(response || 'Recommendation emails sent successfully!', 'success');
        this.isSendingRecommendations = false;
      },
      error: (error) => {
        console.error('Error sending recommendation emails:', error);
        this.showNotificationMessage('Error sending recommendation emails', 'error');
        this.isSendingRecommendations = false;
      }
    });
  }

  // Toggle expanded section
  toggleSection(section: string): void {
    this.expandedSections[section] = !this.expandedSections[section];
  }

  // Set active card for highlighting
  setActiveCard(cardName: string): void {
    this.activeCard = cardName;
    setTimeout(() => {
      if (this.activeCard === cardName) {
        this.activeCard = '';
      }
    }, 2000);
  }

  // Refresh individual sections
  refreshExpiringIngredients(): void {
    this.isLoadingExpiring = true;
    this.loadExpiringIngredients(true);
    this.setActiveCard('expiring');
  }

  refreshDemandPrediction(): void {
    this.isLoadingDemand = true;
    this.loadDemandPrediction(true);
    this.setActiveCard('demand');
  }

  refreshPricingSuggestions(): void {
    this.isLoadingPricing = true;
    this.loadPricingSuggestions(true);
    this.setActiveCard('pricing');
  }

  refreshReservationsPrediction(): void {
    this.isLoadingReservations = true;
    this.loadMissedReservationsPrediction(true);
    this.setActiveCard('reservations');
  }

  // Get risk level based on percentage
  getRiskLevel(percentage: number): string {
    if (percentage >= 70) return 'high';
    if (percentage >= 40) return 'medium';
    return 'low';
  }

  getRiskText(percentage: number): string {
    if (percentage >= 70) return 'High Risk';
    if (percentage >= 40) return 'Medium Risk';
    return 'Low Risk';
  }

  getRecommendationClass(recommendation: string): string {
    switch (recommendation?.toUpperCase()) {
      case 'CONFIRM':
        return 'warning';
      case 'REMIND':
        return 'info';
      default:
        return 'success';
    }
  }

  // Format helpers
  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(value);
  }

  formatDate(date: Date): string {
    return new Date(date).toLocaleString();
  }

  // Notification methods
  showNotificationMessage(message: string, type: string = 'error'): void {
    this.notificationMessage = message;
    this.notificationType = type;

    switch (type) {
      case 'success':
        this.notificationIcon = 'fas fa-check-circle';
        break;
      case 'warning':
        this.notificationIcon = 'fas fa-exclamation-triangle';
        break;
      default:
        this.notificationIcon = 'fas fa-exclamation-circle';
    }

    this.showNotification = true;

    setTimeout(() => {
      this.hideNotification();
    }, 5000);
  }

  hideNotification(): void {
    this.showNotification = false;
  }
}
