using IdentityTest.Models.Identity;
using Microsoft.AspNetCore.Mvc;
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
        public record NA(int[] TableIds, DateTime Start, DateTime End);
        public class NotAvailable
        {
            public IList<NA> BookedDates { get; set; }
        }

        public class AdminPut : IBookingPutPost
        {
            public string UserId { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime BookedDate { get; set; }
            public int Hours { get; set; }
            public int Guests { get; set; }
            public bool isCanceled { get; set; } = false;
            public IList<int> TableIds { get; set; } = new List<int>();
            public static void SetBooking(Booking booking, AdminPut bookingPutDTO)
            {
                booking.UserId = bookingPutDTO.UserId;
                booking.CreatedAt = bookingPutDTO.CreatedAt;
                booking.BookedDate = bookingPutDTO.BookedDate;
                booking.Hours = bookingPutDTO.Hours;
                booking.Guests = bookingPutDTO.Guests;
                booking.isCanceled = bookingPutDTO.isCanceled;
            }
        }

        [ModelMetadataType(typeof(Booking))]
        public class AdminPost : IBookingPutPost
        {
            public int Id { get; set; }
            public string UserId { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime BookedDate { get; set; }
            public int Hours { get; set; }
            public int Guests { get; set; }
            public bool isCanceled { get; set; } = false;
            public IList<int> TableIds { get; set; } = new List<int>();

            public static Booking ToBooking(AdminPost bookingPostDTO)
            {
                return new Booking
                {
                    Id = bookingPostDTO.Id,
                    UserId = bookingPostDTO.UserId,
                    CreatedAt = bookingPostDTO.CreatedAt,
                    BookedDate = bookingPostDTO.BookedDate,
                    Hours = bookingPostDTO.Hours,
                    Guests = bookingPostDTO.Guests,
                    isCanceled = bookingPostDTO.isCanceled,
                };
            }
        }

        [ModelMetadataType(typeof(Booking))]
        public class AdminGet
        {
            public int Id { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime BookedDate { get; set; }
            public int Hours { get; set; }
            public int Guests { get; set; }
            public bool isCanceled { get; set; } = false;
            public IList<TableDTOs.Get> Tables { get; set; }
            public IdentityDTOs.GetUser User { get; set; }

            public static BookingDTOs.AdminGet FromBooking(Booking booking)
            {
                return new BookingDTOs.AdminGet
                {
                    Id = booking.Id,
                    CreatedAt = booking.CreatedAt,
                    BookedDate = booking.BookedDate,
                    Hours = booking.Hours,
                    Guests = booking.Guests,
                    isCanceled = booking.isCanceled,
                    Tables = booking.Tables.Select(TableDTOs.Get.FromTable).ToList(),
                    User = IdentityDTOs.GetUser.FromUser(booking.User)
                };
            }
        }

        [ModelMetadataType(typeof(Booking))]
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

        [ModelMetadataType(typeof(Booking))]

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
