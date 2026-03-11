namespace Template.Domain.Common.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISoftDelete
    {
        /// <summary>
        /// 
        /// </summary>
        bool IsDelete { get; set; }

        /// <summary>
        /// 
        /// </summary>
        DateTime? DeleteAt { get; set; }
    }
}
