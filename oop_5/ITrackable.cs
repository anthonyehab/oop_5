using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }
}
