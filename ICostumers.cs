using Domain.Models.DTO;
using System;
using System,colection.Generic;
using System.linq;
using System.text;
using System.threading.task;

namespace Domian.Models.interfaces
{
	public interface ICustomer
	{

        Task<List<CustomerDto>> GetCustumers();
        Task<CustumerDTO>> GetCustumersById(string CustumerId);

    }
}
