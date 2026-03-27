namespace JobPortalMicroservices
{
    public class DashboardServices
    {
        private readonly HttpClient _httpClient;
        public DashboardServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<int> GetTotalJobs()
        {
            var response = await _httpClient.GetAsync("http://localhost:5001/api/jobs");
            response.EnsureSuccessStatusCode();
            var totalJobs = await response.Content.ReadAsStringAsync();
            return int.Parse(totalJobs);
        }
    }
}
