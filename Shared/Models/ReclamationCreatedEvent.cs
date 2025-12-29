using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Models
{
	public class ReclamationCreatedEvent
	{
		public int ReclamationId { get; set; }
		public int InterventionId { get; set; }
		public int ClientId { get; set; }
		public int ProductId { get; set; }
		public string Description { get; set; } = String.Empty;

	}
}
