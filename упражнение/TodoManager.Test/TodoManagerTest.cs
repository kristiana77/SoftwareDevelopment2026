using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using упражнение;


namespace TodoManager.Test
{
    [TestFixture]
    internal class TodoManagerTest
    {
        [TestCase(-1,true,true)]
        [TestCase(-1,false,true)]
        [TestCase(1,false,false)]
        [TestCase(1,true,true)]
        [TestCase(0,false,false)]
        [TestCase(0,true,true)]

        public void Deserialize_withDifferentDueDates_PreservesCompletionStatus(int dayFromToday,bool savedStatus,bool expectedStatus)
        {
            DateTime dueDate=DateTime.Today.AddDays(dayFromToday);

            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
                Title = "",
                Description = "",
                DueDate = dueDate,
                IsCompleted=savedStatus

            });


            TodoItem? todo = JsonSerializer.Deserialize<TodoItem>(json);

            Assert.That(todo, Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.DueDate,Is.EqualTo(dueDate));




        }

    }
}
