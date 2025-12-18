using TitiVat.Data;
using TitiVat.Models;

namespace TitiVat.Service
{
    public interface IEmployeeService
    {
        Profile GetEmployeeByTcn(int tcn);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly TitiVateContext _context;

        public EmployeeService(TitiVateContext context)
        {
            _context = context;
        }

        public Profile GetEmployeeByTcn(int tcn)
        {
            var employee = _context.Profile
                .FirstOrDefault(e => e.TCN == tcn);

            if (employee == null)
                return null;

            return new Profile
            {
                Name = employee.Name,
                TCN = employee.TCN

            };
        }
    }

}
