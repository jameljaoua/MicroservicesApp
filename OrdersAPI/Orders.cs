using System.ComponentModel.DataAnnotations;

namespace OrdersAPI
{
	public class Orders
	{
		[Key]
		public int OrdersId { get; set; }
		public DateTime OrderDate { get; set; } = DateTime.Now; // Date de la transaction
		public int? ClientId { get; set; }
		public int ProductId { get; set; }
	}
}
