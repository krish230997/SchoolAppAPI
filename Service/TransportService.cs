using SchoolApi.Models;
using SchoolApi.Data;
using Microsoft.EntityFrameworkCore;

namespace SchoolApi.Service
{
    public class TransportService : TransportRepo
    {
        private readonly ApplicationDbContext db;

        public TransportService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public string AddTransport(Transport transport)
        {
            var existingTransport = db.Transports.FirstOrDefault(x => x.VehicleNumber == transport.VehicleNumber);
            if (existingTransport != null)
            {
                return "Transport with this vehicle number already exists.";
            }
            else
            {
                db.Transports.Add(transport);
                db.SaveChanges();
                return "Transport added successfully.";
            }
        }

        public List<Transport> GetAllTransport()
        {
            return db.Transports.ToList();
        }

        public void UpdateTransport(Transport transport)
        {
            db.Transports.Update(transport);
            db.SaveChanges();
        }

        public void DeleteTransport(int id)
        {
            var transport = db.Transports.Find(id);
            if (transport != null)
            {
                db.Transports.Remove(transport);
                db.SaveChanges();
            }
        }
    }
}
