using TypesOfClasses;

public class Program
{
    public static void Main(string[] args)
    {
        ClinicService<Patient> csp = new ClinicService<Patient>();
        Patient patient1 = new Patient();
        patient1.Id = 1;
        patient1.Name = "xyz";
        patient1.DOB = DateTime.Now;
        csp.AddToList(patient1);
        Patient patient2 = new Patient();
        patient2.Id = 1;
        patient2.Name = "xyz";
        patient2.DOB = DateTime.Now;
        csp.AddToList(patient2);
        var list=csp.GetList();
        Console.WriteLine(list.Count);
        foreach(var item in list)
        {
            Console.WriteLine($"{item.Id},{item.Name},{item.DOB}");
        }
        ClinicService<Doctor> csd= new ClinicService<Doctor>();
        Doctor doctor = new Doctor();
        doctor.Id = 1;
        doctor.Name = "prashanth";
        doctor.Specialization = "string";
        csd.AddToList(doctor);
        Doctor doctor2 = new Doctor();
        doctor2.Id = 2;
        doctor2.Name = "prashanth";
        doctor2.Specialization = "string";
        csd.AddToList(doctor);
        var doctorList = csd.GetList();
        
        foreach (var item in doctorList)
        {
            Console.WriteLine($"{item.Id},{item.Name},{item.Specialization}");
        }


    }
}
