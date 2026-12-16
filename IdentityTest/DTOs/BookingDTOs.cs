using IdentityTest.Models.Identity;
using RestorantBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace RestorantBackend.DTOs
{
    public interface IBookingPutPost
    {
        DateTime BookedDate { get; }
        int Hours { get; }
        int Guests { get; }
        IList<int> TableIds { get; }
    }

    public class BookingDTOs
    {
        [MetadataType(typeof(Booking))]
        public class UserGet
        {
            public int Id { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime BookedDate { get; set; }
            public int Hours { get; set; }
            public int Guests { get; set; }
            public IList<TableDTOs.Get> Tables { get; set; }
            public bool isCanceled { get; set; } = false;

            public static UserGet FromBooking(Booking booking)
            {
                return new UserGet
                {
                    Id = booking.Id,
                    CreatedAt = booking.CreatedAt,
                    BookedDate = booking.BookedDate,
                    Hours = booking.Hours,
                    Guests = booking.Guests,
                    isCanceled = booking.isCanceled,
                    Tables = booking.Tables.Select(TableDTOs.Get.FromTable).ToList()
                };
            }
        }

        [MetadataType(typeof(Booking))]

        public class UserPut : IBookingPutPost
        {
            public DateTime BookedDate { get; set; }
            public int Hours { get; set; }
            public int Guests { get; set; }
            [Required]
            public IList<int> TableIds { get; set; } = new List<int>();

            public static void SetBooking(Booking booking, UserPut bookingPutDTO)
            {
                booking.BookedDate = bookingPutDTO.BookedDate;
                booking.Hours = bookingPutDTO.Hours;
                booking.Guests = bookingPutDTO.Guests;
            }
        }

        public class UserPost : IBookingPutPost
        {
            public DateTime BookedDate { get; set; }
            public int Hours { get; set; }
            public int Guests { get; set; }
            [Required]
            public IList<int> TableIds { get; set; } = new List<int>();

            public static Booking ToBooking(UserPost bookingPostDTO)
            {
                return new Booking
                {
                    BookedDate = bookingPostDTO.BookedDate,
                    Hours = bookingPostDTO.Hours,
                    Guests = bookingPostDTO.Guests,
                    Tables = new List<Table>()
                };
            }
        }
    }
}
