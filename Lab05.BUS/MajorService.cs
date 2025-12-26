using Lab05.DAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class MajorService
    {
        private QLSV context = new QLSV();

        public List<Major> GetAll()
        {
            return context.Majors.ToList();
        }

        public List<Major> GetByFacultyId(int facultyId)
        {
            return context.Majors.Where(m => m.FacultyID == facultyId).ToList();
        }

        public Major FindById(int facultyId, int majorId)
        {
            return context.Majors.FirstOrDefault(x => x.FacultyID == facultyId && x.MajorID == majorId);
        }

        public void InsertUpdate(Major major)
        {
            var existing = context.Majors.FirstOrDefault(m => m.FacultyID == major.FacultyID && m.MajorID == major.MajorID);
            if (existing == null)
            {
                context.Majors.Add(major);
            }
            else
            {
                existing.Name = major.Name;
            }
            context.SaveChanges();
        }

        public void Delete(int facultyId, int majorId)
        {
            var major = context.Majors.FirstOrDefault(m => m.FacultyID == facultyId && m.MajorID == majorId);
            if (major != null)
            {
                context.Majors.Remove(major);
                context.SaveChanges();
            }
        }
    }
}