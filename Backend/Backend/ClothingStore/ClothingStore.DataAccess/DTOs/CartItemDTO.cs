namespace ClothingStore.DataAccess.DTOs
{
  //public class CartItemDTO
  //{
  //    public int Id { get; set; }
  //    public int ProductId { get; set; }
  //    public int CartId { get; set; }
  //    public int Quantity { get; set; }
  //    public string? Size { get; set; }
  //    public string? Color { get; set; }
  //}


  public class CartItemDTO
  {
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int CartId { get; set; }
    public int Quantity { get; set; }
    public string? Size { get; set; }
    public string? Color { get; set; }

    // ✅ دول لازم يتضافوا علشان Angular بيبعتهم
    public decimal? Price { get; set; }
    public string? ProductName { get; set; }
    public string? Description { get; set; }
    public string? Image { get; set; }
  }


}
