using Domain.Interfaces;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class BookingRepository(ApplicationDbContext context) : IBookingRepository
{
}
