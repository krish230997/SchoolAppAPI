using SchoolApi.Models;
using System.Collections.Generic;

namespace SchoolApi.Service
{
    public interface TransportRepo
    {
        string AddTransport(Transport transport);
        List<Transport> GetAllTransport();
        void UpdateTransport(Transport transport);
        void DeleteTransport(int id);
    }
}
