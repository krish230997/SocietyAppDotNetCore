using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sociosphere.Models
{
    public class ChatMessage
    {
		[Key]
		public int Id { get; set; }

		[Required]
		public string SenderId { get; set; }

		[Required]
		public string ReceiverId { get; set; }

		[Required]
		public string Content { get; set; }

		public DateTime Timestamp { get; set; }

		[ForeignKey("SenderId")]
		public virtual userreg Sender { get; set; }

		[ForeignKey("ReceiverId")]
		public virtual userreg Receiver { get; set; }

	
	}
}