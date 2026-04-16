using Restaurant.Models;
public interface IMenuItem
{
  List<MenuItem> GetAll(); 
  MenuItem GetById(int id); 
  void Add(MenuItem menuItem); 
}