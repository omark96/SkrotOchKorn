using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class MachineService(IMachineRepository machineRepository) : IMachineService
{
    public async Task<List<Machine>> GetAllAsync()
    {
        return await machineRepository.GetAllAsync();
    }
}
