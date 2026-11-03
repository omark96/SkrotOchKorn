using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class BookingService(IBookingRepository bookingRepository) : IBookingService
{
}
