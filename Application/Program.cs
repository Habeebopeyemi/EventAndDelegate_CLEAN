using MediatR;
using Domain.Entities;
using Core.Notifications;
using Microsoft.Extensions.DependencyInjection;
using static Application.Utility;

class Program
{
    static async Task Main()
    {
        // Register MediatR
        var services = new ServiceCollection();
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<SongEventNotification>();
        });
        var provider = services.BuildServiceProvider();

        var mediator = provider.GetRequiredService<IMediator>();
        var player = new MusicPlayer();

        while (true)
        {
            Console.WriteLine("\nEnter action: PLAY, PAUSE, STOP, SKIP, EXIT");
            string action = Sanitize(Console.ReadLine()).ToUpper();

            if (action == "EXIT") break;

            Console.Write("Song title: ");
            string title = Sanitize(Console.ReadLine());

            switch (action)
            {
                case "PLAY":
                    player.Play(title);
                    break;

                case "PAUSE":
                    player.Pause(title);
                    break;

                case "STOP":
                    player.Stop(title);
                    break;

                case "SKIP":
                    Console.Write("Next song: ");
                    string next = Sanitize(Console.ReadLine());
                    player.Skip(title, next);
                    break;
            }

            // Dispatch domain events through MediatR
            foreach (var evt in player.DomainEvents)
            {
                await mediator.Publish(new SongEventNotification(evt));
            }

            player.ClearEvents();
        }
    }
}