using Restaurant.Models;
public interface ICategory
{
  List<Category> GetAll(); 
  Category GetById(int id); 
  void Add(Category category); 
}
   
