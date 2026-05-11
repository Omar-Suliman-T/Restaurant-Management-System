
export interface Reservation{
  reservationId:number |null
  creationDate:Date | null
  status:string | null
  numberOfPeople:number | null
  reservationTime:string | null
  specialRequests:string | null
  reservationDate:Date | null
  customerId:number | null
  customerFirstName:string|null
  customerLastName:string |null
}
export interface MissedReservationPrediction {
  reservationId: number;
  customerName: string;
  riskPercentage: number;
  reason: string;
  recommendation: string;
}

