using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Repository
{
    public interface IDataAccess
    {
        List<HealthRecord> GetMachineHealthData(DateTime startDate, DateTime endDate, string shift);
    }
}
