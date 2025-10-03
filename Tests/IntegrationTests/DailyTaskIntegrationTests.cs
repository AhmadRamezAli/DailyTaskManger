using Application.Commands.DailyTasks.CreateDailyTask;
using Application.Dtos;
using Domain.Utils;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.Options;
using FluentAssertions;

namespace Tests.IntegrationTests
{
    using System.Net;
    using System.Net.Http.Json;
    using Application.Dtos;
    using Application.Queries.DailyTasks.GetAll;
    using Domain.Utils;
    using FluentAssertions;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Xunit;

    namespace Tests.IntegrationTests
    {
        public class DailyTaskIntegrationTests
            : IClassFixture<WebApplicationFactory<Program>>
        {
            private readonly HttpClient _client;

            public DailyTaskIntegrationTests(WebApplicationFactory<Program> factory)
            {
                _client = factory.CreateClient();
            }

            [Fact]
            public async Task GetAll_ShouldReturnOk()
            {
                // Arrange (parameters for pagination)
                int page = 1;
                int pageSize = 2;

                // Act
                var response = await _client.GetAsync($"/api/daily-task/get-all?page={page}&pageSize={pageSize}");

                // Assert
                response.StatusCode.Should().Be(HttpStatusCode.OK);

                var result =  response.Content.ReadFromJsonAsync<Result<PaginatedResult<GetAllDailyTaskQuery>>>();
                result.Should().NotBeNull();
                result.Result.Success.Should().BeTrue();
                result.Result.Data.Should().NotBeNull();
                result.Result.Data.Data.Should().NotBeEmpty(); // Paginated list inside Result
                result.Result.Data.Page.Should().Be(page);
                result.Result.Data.PageSize.Should().Be(pageSize);
            }

        }
    }

}