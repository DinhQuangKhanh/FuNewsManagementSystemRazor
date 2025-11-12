namespace BusinessObject.VM;

public class NewsArticleViewModel
{
    public string NewsArticleID { get; set; }
    public string NewsTitle { get; set; }
    public string Headline { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string NewsSource { get; set; }
    public string NewsContent { get; set; }
    public bool? NewsStatus { get; set; }

    public short? CategoryID { get; set; }
    public string CategoryName { get; set; }

    public string CreatedByName { get; set; }
    public short? CreatedByID { get; set; }
    public string UpdatedByName { get; set; }
    public short? UpdatedByID { get; set; }
    public DateTime? ModifiedDate { get; set; }
}