using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface IMachineRepository
{
    Task<List<Machine>> GetAllAsync();
}
