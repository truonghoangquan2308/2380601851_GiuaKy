using System.Collections.Generic;
using System.Linq;
using System;
using System.Text.Json;
using Shouldly;
using TOEIC.Toeic;
using Xunit;

namespace TOEIC.Tests.Toeic;

public class AttemptOptionShuffle_Tests
{
    [Fact]
    public void Shuffle_Preserves_All_Option_Ids_Without_Duplicates()
    {
        var original = new[] { 101L, 205L, 303L, 404L }.ToList();
        var shuffled = new List<long>(original);

        AttemptAppService.Shuffle(shuffled);

        shuffled.Count.ShouldBe(4);
        shuffled.OrderBy(x => x).ShouldBe(original.OrderBy(x => x));
        shuffled.Distinct().Count().ShouldBe(4);
    }

    [Fact]
    public void Shuffle_Does_Not_Change_Answer_Key_Mapping()
    {
        var options = new[]
        {
            new TestOption { Id = 10, IsCorrect = false },
            new TestOption { Id = 20, IsCorrect = true },
            new TestOption { Id = 30, IsCorrect = false },
            new TestOption { Id = 40, IsCorrect = false }
        }.ToList();
        var correctOptionId = options.Single(x => x.IsCorrect).Id;

        AttemptAppService.Shuffle(options);

        options.Single(x => x.Id == correctOptionId).IsCorrect.ShouldBeTrue();
    }

    [Fact]
    public void InExamQuestionDto_Does_Not_Serialize_Answer_Key()
    {
        var dto = new AttemptQuestionDto
        {
            QuestionId = 7,
            Options =
            {
                new AttemptOptionDto { OptionId = 42, DisplayOrder = 1, DisplayLabel = "A", Content = "First" }
            }
        };
        var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        json.Contains("\"isCorrect\"", System.StringComparison.OrdinalIgnoreCase).ShouldBeFalse();
        json.Contains("\"correctOptionId\"", System.StringComparison.OrdinalIgnoreCase).ShouldBeFalse();
    }

    [Fact]
    public void CalculateDeadline_Uses_Duration_When_Session_Ends_Later()
    {
        var started = new DateTime(2026, 12, 21, 9, 0, 0);
        var sessionEnd = new DateTime(2026, 12, 21, 11, 0, 0);

        AttemptAppService.CalculateDeadline(started, 60, sessionEnd).ShouldBe(new DateTime(2026, 12, 21, 10, 0, 0));
    }

    [Fact]
    public void CalculateDeadline_Uses_Session_End_When_It_Comes_First()
    {
        var started = new DateTime(2026, 12, 21, 9, 0, 0);
        var sessionEnd = new DateTime(2026, 12, 21, 9, 30, 0);

        AttemptAppService.CalculateDeadline(started, 75, sessionEnd).ShouldBe(sessionEnd);
    }

    [Fact]
    public void AttemptResult_Does_Not_Mark_Real_RawScore_As_Demo()
    {
        var result = new AttemptResultDto
        {
            RawScore = 12,
            TotalQuestions = 20,
            IsDemo = false
        };
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        json.ShouldContain("\"rawScore\":12");
        json.ShouldContain("\"isDemo\":false");
    }

    private class TestOption
    {
        public long Id { get; set; }
        public bool IsCorrect { get; set; }
    }
}
