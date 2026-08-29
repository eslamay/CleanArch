using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Domain.Exception
{
    public class NotFoundException :System.Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
