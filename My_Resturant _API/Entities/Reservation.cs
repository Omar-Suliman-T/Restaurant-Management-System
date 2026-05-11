using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Resturant.Entities
{
    public class Reservation : MainEntity
    {
        public string reservationTime { get; set; }

        public int numberOfPeople { get; set; }

        public string? specialRequests { get; set; }

        public DateOnly ReservationDate { get; set; }

        public int? status { get; set; }

        [ForeignKey(nameof(status))]
        public LookupItem? StatusLookup { get; set; }
        public int Personid { get; set; }

        [ForeignKey(nameof(Personid))]
        public virtual Person Person { get; set; }
    }
}