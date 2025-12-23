namespace BackTemplate.Net10.Interfaces
{
    public interface IAccountService
    {
        public void GetAsync(long id);
        public void GetAllAsync();
        public void UpdateAsync();
        public void DeleteAsync(long id);
        public void CreateAsync();
    }
}
