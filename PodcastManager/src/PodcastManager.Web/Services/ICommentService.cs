// Author: Mahedee Hasan
// Description: Defines comment business operations for the DynamoDB-backed comment store.
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Services;

public interface ICommentService
{
    Task<IReadOnlyList<CommentItem>> GetByEpisodeIdAsync(string episodeId, CancellationToken cancellationToken = default);

    Task<CommentItem> CreateAsync(CommentItem comment, CancellationToken cancellationToken = default);

    Task UpdateAsync(CommentItem comment, CancellationToken cancellationToken = default);
}