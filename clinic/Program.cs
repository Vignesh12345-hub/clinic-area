// See https://aka.ms/new-console-template for more informati
using clinic;
using System.Xml.Linq;


public class Program
{ 

    public static void Main()
        {

        var cl = new clinic();

        var d = new Doctor(
                speclization: "Cardiology",
                consulationfee: 500m,
                Id: 1,
                Name: "Dr. Meera",
                Phone: 9876543210
            );
            cl.AddDoctor(d);

        var p = new Patient(
            Dateofbirth: new DateTime(1999, 5, 26),
            gender: "Male",
            Bloodgroup: "O+",
            allgeries: "Peanuts",
            Notes: "N/A",
            Id: 1,
            Name: "Vignesh Kumar",
            Phone: 9123456780
        );
            cl.AddPatient(p);

            var a = new Appointment
            {
                doctor = d,
                patient = p,
                when = new DateTime(2026, 3, 5, 10, 30, 0), 
                reason = "First visit"
            };
            cl.ScheduleAppointment(a);  
            a.Print();
            cl.GenerateInvoice(a);

            Console.WriteLine();
            d.Role();
            d.Describe();

            p.Role();
            p.Describe();
        }
    }
}
}
                   