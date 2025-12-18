namespace TitiVat.Models
{
    public class WSysEmail
    {
        public int ID { get; set; }
        public string SettingType { get; set; } = "Email";
        public string? SettingKey { get; set; }
        public string? SettingValue { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    public class WEmailLog
    {
        public int ID { get; set; }
        public string? EmailTo { get; set; }
        public string? Subject { get; set; }
        public DateTime SendDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";
        public string? ErrorMessage { get; set; }
        public int RetryCount { get; set; } = 0;
        public DateTime? LastRetryDate { get; set; }
        public string? MessageBody { get; set; }
        public string SystemName { get; set; } = "TitiVate";
        public ICollection<WEmailAttachment>? Attachments { get; set; }
    }

    public class WEmailTemp
    {
        public int ID { get; set; }
        public string? TemplateName { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime LastModified { get; set; } = DateTime.UtcNow;
        public string LanguageCode { get; set; } = "en-US";
    }

    public class WEmailAttachment
    {
        public int ID { get; set; }
        public int EmailLogID { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public int FileSize { get; set; }
        public string?  ContentType { get; set; }
        public string? StorageType { get; set; } = "Local";
        public WEmailLog? EmailLog { get; set; }
    }

    // EmailSettings.cs
    public class EmailSettings
    {
        public string? SmtpServer { get; set; }
        public int Port { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? FromName { get; set; }
        public string? FromAddress { get; set; }
        public bool EnableSSL { get; set; }
        public int Timeout { get; set; }
    }
    public class EmailMessage
    {
        public List<EmailAddress> To { get; set; } = new();
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public List<EmailAttachment> Attachments { get; set; } = new();
    }

    public class EmailAddress
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
    }

    public class EmailAttachment
    {
        public string? FileName { get; set; }
        public byte[]? Content { get; set; }
    }

    public class EmailSendResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }
}