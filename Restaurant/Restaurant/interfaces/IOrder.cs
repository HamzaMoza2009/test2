using Restaurant.Models;
 public interface IOrder
 {
    List<Order> GetAll(); 
    Order GetById(int id); 
    void Add(Order order); 
 }