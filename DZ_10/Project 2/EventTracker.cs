using System;

namespace DZ_10
{
    public delegate void HobbyEventHandler(HobbyEvent hobbyEvent);

    public class EventTracker
    {
        public event HobbyEventHandler? EventHappened;

        /// <summary>
        /// Публикует событие всем подписчикам и возвращает число реакций
        /// </summary>
        public int Publish(HobbyEvent hobbyEvent)
        {
            if (hobbyEvent == null)
                throw new ArgumentNullException(nameof(hobbyEvent), "Событие не может быть пустым!");

            Console.WriteLine($"\nНовое событие: {hobbyEvent}");
            EventHappened?.Invoke(hobbyEvent);

            if (hobbyEvent.Reactions == 0)
                Console.WriteLine("Это событие никого не заинтересовало.");

            return hobbyEvent.Reactions;
        }
    }
}