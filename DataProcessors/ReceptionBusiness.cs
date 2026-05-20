using CevicheSys_Pro.Data;
using CevicheSys_Pro.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CevicheSys_Pro.DataProcessors
{
    public class ReceptionBusiness
    {
        private List<Reception> _receptionsList;
        private DataService<Reception> _dataService;

        public ReceptionBusiness()
        {
            _dataService = new DataService<Reception>("receptions.json");
            _receptionsList = _dataService.LoadData();
        }

        public string RegisterNewReception(Reception reception)
        {
            // Regla de Negocio: No aceptar recepciones con fecha futura
            if (reception.Date > System.DateTime.Now)
                return "Error: La fecha de recepción no puede ser futura.";

            reception.Status = "Verified";
            _receptionsList.Add(reception);
            _dataService.SaveData(_receptionsList);
            return "Recepción registrada y verificada.";
        }
    }
}
