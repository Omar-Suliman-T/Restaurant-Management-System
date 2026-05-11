import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { AuthService } from './auth.service';
import { Observable, BehaviorSubject, tap } from 'rxjs';
import { MissedReservationPrediction } from '../interFaces/Reservation';
@Injectable({
  providedIn: 'root'
})
export class AiDashboardService {
  private baseUrl: string = 'https://localhost:7243/api/Ai';

  // BehaviorSubjects to cache data
  private expiringIngredientsSubject = new BehaviorSubject<string[] | null>(null);
  private demandPredictionsSubject = new BehaviorSubject<string[] | null>(null);
  private pricingSuggestionsSubject = new BehaviorSubject<string[] | null>(null);
  private missedReservationsSubject = new BehaviorSubject<MissedReservationPrediction[] | null>(null);

  // Public observables
  public expiringIngredients$ = this.expiringIngredientsSubject.asObservable();
  public demandPredictions$ = this.demandPredictionsSubject.asObservable();
  public pricingSuggestions$ = this.pricingSuggestionsSubject.asObservable();
  public missedReservations$ = this.missedReservationsSubject.asObservable();

  constructor(
    private http: HttpClient,
    private auth: AuthService
  ) {}

  private getHeaders(): HttpHeaders {
    const token = this.auth.GetToken();
    let headers = new HttpHeaders({
      'Content-Type': 'application/json'
    });

    if (token) {
      const cleanToken = token.replace(/^"|"$/g, '');
      headers = headers.set('token', cleanToken);
    }

    return headers;
  }

  // Get expiring ingredients with caching
  getExpiringIngredients(forceRefresh: boolean = false): Observable<string[]> {
    if (!forceRefresh && this.expiringIngredientsSubject.value) {
      return this.expiringIngredients$ as Observable<string[]>;
    }

    return this.http.get<string[]>(`${this.baseUrl}/expiring-ingredients`, {
      headers: this.getHeaders()
    }).pipe(
      tap(data => this.expiringIngredientsSubject.next(data))
    );
  }

  // Get demand prediction with caching
  getDemandPrediction(forceRefresh: boolean = false): Observable<string[]> {
    if (!forceRefresh && this.demandPredictionsSubject.value) {
      return this.demandPredictions$ as Observable<string[]>;
    }

    return this.http.get<string[]>(`${this.baseUrl}/predict-orders`, {
      headers: this.getHeaders()
    }).pipe(
      tap(data => this.demandPredictionsSubject.next(data))
    );
  }

  // Get pricing suggestions with caching
  getPricingSuggestions(forceRefresh: boolean = false): Observable<string[]> {
    if (!forceRefresh && this.pricingSuggestionsSubject.value) {
      return this.pricingSuggestions$ as Observable<string[]>;
    }

    return this.http.get<string[]>(`${this.baseUrl}/suggest-pricing`, {
      headers: this.getHeaders()
    }).pipe(
      tap(data => this.pricingSuggestionsSubject.next(data))
    );
  }

  // Get missed reservations prediction with caching
  getMissedReservationsPrediction(forceRefresh: boolean = false): Observable<MissedReservationPrediction[]> {
    if (!forceRefresh && this.missedReservationsSubject.value) {
      return this.missedReservations$ as Observable<MissedReservationPrediction[]>;
    }

    return this.http.get<MissedReservationPrediction[]>(`${this.baseUrl}/predict-missed-reservations`, {
      headers: this.getHeaders()
    }).pipe(
      tap(data => this.missedReservationsSubject.next(data))
    );
  }

  // Send recommendation emails
  sendRecommendationEmails(): Observable<string> {
    return this.http.post(`${this.baseUrl}/send-recommendations`, {}, {
      headers: this.getHeaders(),
      responseType: 'text'as const
    });
  }

  // Clear all cached data (optional, for logout)
  clearCache(): void {
    this.expiringIngredientsSubject.next(null);
    this.demandPredictionsSubject.next(null);
    this.pricingSuggestionsSubject.next(null);
    this.missedReservationsSubject.next(null);
  }
}
