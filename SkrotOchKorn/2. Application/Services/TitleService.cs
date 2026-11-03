using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class TitleService(ITitleRepository titleRepository) : ITitleService
{
}
