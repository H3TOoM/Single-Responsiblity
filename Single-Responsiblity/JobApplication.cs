using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsiblity
{
    internal class JobApplication
    {
        // JobApplication class is responsible for handling job applications
        public int SubmitApplication(int jobVacancyId, string applicantName, string applicantEmail, string resume)
        {
            // Code to submit a job application to the database
            // Returns the ID of the newly created job application
            return 1; // Placeholder return value
        }
        public void UpdateApplication(int id, string applicantName, string applicantEmail, string resume)
        {
            // Code to update the job application in the database
        }
        public void DeleteApplication(int id)
        {
            // Code to delete the job application from the database
        }
    }
}
