using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagementSystem.DAL.presistence.models
{
    public abstract class BaseEntity<Tkey>
    {
        public Tkey Id { get; set; }
    }
}
