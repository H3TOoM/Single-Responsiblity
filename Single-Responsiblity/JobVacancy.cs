using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsiblity
{
    internal class JobVacancy
    {
        // JobVacancy class is responsible for handling job vacancies
        public int CreateJobVacancy(string title, string description, string location)
        {
            // Code to create a job vacancy in the database
            // Returns the ID of the newly created job vacancy
            return 1; // Placeholder return value
        }

        public void UpdateJobVacancy(int id, string title, string description, string location)
        {
            // Code to update the job vacancy in the database
        }

        public void DeleteJobVacancy(int id)
        {
            // Code to delete the job vacancy from the database
        }
    }
}
