using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoService
{
    internal class RepairingTask
    {
        private string number;
        private DateTime taskDate;
        private string description;
        private string master;
        private byte[] carPhoto;
        private string carModel;
        private string regNumber;

        // CRUD-запросы
        private string initQuery;
        private string addPictQuery;

        public string InitQuery { get { return initQuery; } }
        public string AddPictQuery { get { return addPictQuery; } }

        public RepairingTask()
        {
            initQuery = @"CREATE TABLE IF NOT EXISTS Jobs (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                number VARCHAR(10),
                taskDate VARCHAR(10),
                description VARCHAR(200),
                master VARCHAR(30),
                carPhoto BLOB,
                carModel VARCHAR(30),
                regNumber VARCHAR(10)
            );";

            addPictQuery = @"INSERT INTO Jobs (number, carPhoto) VALUES (@Number, @Content)";
        }
    }
}