// Author: Mahedee Hasan
// Description: DynamoDB-backed comment service for listing and writing episode comments.
using PodcastManager.Web.Data;
using PodcastManager.Web.Models;
using Microsoft.Extensions.Logging;

namespace PodcastManager.Web.Services;

public sealed class CommentService(CommentRepository commentRepository, ILogger<CommentService> logger) : ICommentService
{
    public async Task<IReadOnlyList<CommentItem>> GetByEpisodeIdAsync(string episodeId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await commentRepository.GetByEpisodeIdAsync(episodeId, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Failed to load comments for episode {EpisodeId}.", episodeId);
            return [];
        }
    }

    public async Task<CommentItem> CreateAsync(CommentItem comment, CancellationToken cancellationToken = default)
    {
        comment.Timestamp = comment.Timestamp == default ? DateTime.UtcNow : comment.Timestamp;
        comment.CommentID = string.IsNullOrWhiteSpace(comment.CommentID) ? Guid.NewGuid().ToString("N") : comment.CommentID;
        return await commentRepository.SaveAsync(comment, cancellationToken);
    }

    public async Task UpdateAsync(CommentItem comment, CancellationToken cancellationToken = default)
    {
        await commentRepository.SaveAsync(comment, cancellationToken);
    }
}