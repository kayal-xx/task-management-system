namespace TaskManagementApi.DTOs
{
    public class TaskItemResponseDto
    {
        public int TaskID { get; set; }
        public string Title{ get; set; }
        public string Description{ get; set; }
        public string Status{ get; set; }
        public DateTime CreatedDate { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
    }
}
