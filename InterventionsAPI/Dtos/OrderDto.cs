namespace InterventionsAPI.Dtos
{
	public class OrderDto
	{
		public int OrdersId { get; set; }
		public DateTime OrderDate { get; set; } = DateTime.Now; 
		public int ProductId { get; set; }
	}
}
