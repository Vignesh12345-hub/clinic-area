namespace clinic
{
    public abstract class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Phone { get; set; }
        public Person(int id, string name, double phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
        }
        public abstract void Role();
        public virtual void Describe()
        {
            Console.WriteLine($"Name: <Name>, Phone: <Phone>");
        }

    }
    public class Doctor : Person
    {
        public Doctor(string speclization, decimal consulationfee, int Id, string Name, double Phone) : base(Id, Name, Phone)
        {
            speclization = speclization;
            consulationfee = consulationfee;
        }
        public override void Role()
        {
            Console.WriteLine($"Role:<role>");
        }
        public override void Describe()
        {
            Console.WriteLine($"speclization : <speclization>, consulationfee:<consulation fee>");
        }
    }

    public class Patient : Person
    {
        public DateTime Dateofbirth { get; set; }
        public string gender { get; set; }
        public string Bloodgroup { get; set; }
        public string allgeries { get; set; }
        public string Notes { get; set; }

        public Patient(DateTime Dateofbirth, string gender, string Bloodgroup, string allgeries, string Notes, int Id, string Name, double Phone) : base(Id, Name, Phone) { }
        public override void Role()
        {
            Console.WriteLine($"patient : <patient>");
        }
        public override void Describe()
        {
            Console.WriteLine($"Id :<Id>,Name :<Name>,Phone :<Phone>,Dateofbirth : <Dateofbirth>,gender:<gender>,bloodgroup:<bloodgroup>,allgeries:<allgeries>,Notes:<Notes>");
        }
    }
    public interface ischedulable
    {
        void Schedule(DateTime when);
        void cancel(string reason);
    }
    public interface iBillable
    {
        decimal CalculateAmount();
    }
    public interface iprintable
    {
        void Print();
    }
    public class Appointment : ischedulable, iBillable, iprintable
    {
        public Doctor doctor { get; set; }
        public Patient patient { get; set; }
        public DateTime when { get; set; }
        public string reason { get; set; }
        public void Schedule(DateTime when)
        {
            when = when;
            Console.WriteLine($"Appointment scheduled for {when}");
        }
        public void cancel(string reason)
        {
            this.reason = reason;
            Console.WriteLine($"Appointment canceled due to: {reason}");
        }
        public decimal CalculateAmount()
        {
            return doctor.consulationfee;
        }
        public void Print()
        {
            Console.WriteLine($"Appointment Details:\nDoctor: {doctor.Name}\nPatient: {patient.Name}\nDate: {when}\nReason: {reason}\nAmount: {CalculateAmount()}");
        }
    }
    public class invoice : iBillable, iprintable
    {
        public Appointment appointment { get; set; }
        public decimal CalculateAmount()
        {
            return appointment.CalculateAmount();
        }
        public void Print()
        {
            Console.WriteLine($"Invoice Details:\nDoctor: {appointment.doctor.Name}\nPatient: {appointment.patient.Name}\nDate: {appointment.when}\nReason: {appointment.reason}\nAmount: {CalculateAmount()}");
        }
    }
    public class  clinic
    {
        List<Doctor> doctors = new List<Doctor>();
        public void AddDoctor(Doctor doctor)
        {
            doctors.Add(doctor);
        }
            List<Patient> patients = new List<Patient>();
        public void AddPatient(Patient patient)
        {
            patients.Add(patient);
        }
        List<Appointment> appointments = new List<Appointment>();
        public void ScheduleAppointment(Appointment appointment)
        {
            appointments.Add(appointment);
            appointment.Schedule(appointment.when);
        }
        List<invoice> invoices = new List<invoice>();
        public void GenerateInvoice(Appointment appointment)
        {
            invoice newInvoice = new invoice { appointment = appointment };
            invoices.Add(newInvoice);
            newInvoice.Print();
        }

    }
    public static class Appconfig
    { 
        public static string currency {  get; set; }
        static  Appconfig() 
        {
            currency = "rupees";
        }
        public static string Money(decimal amount)
        {
            return $"{amount} {currency}";
        }
        public static string Money(double value)
        {
            return $"{value} {currency}";
        }
    }






























}
