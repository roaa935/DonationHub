using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Results
{
    public record Error(string Code ,string Message, int StatusCode)
    {
        public static readonly Error None = new("", "",200);
    }
}
