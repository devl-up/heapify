using Microsoft.AspNetCore.Mvc;

namespace Heapify.IntegrationTests.Common.Extensions;

public static class HttpResponseMessageExtensions
{
    extension(HttpResponseMessage response)
    {
        /// <summary>
        /// Reads the problem body without per-request data (trace id), so two responses can be compared.
        /// Returns null when the response has no body.
        /// </summary>
        public async Task<object?> ReadComparableProblemAsync()
        {
            if (response.Content.Headers.ContentLength is 0)
            {
                return null;
            }

            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            return problem is null
                ? null
                : new { problem.Type, problem.Title, problem.Status, problem.Detail };
        }
    }
}
