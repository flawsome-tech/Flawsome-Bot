namespace Flawsome_Bot;

using Discord;
using Discord.WebSocket;
using Flawsome_Bot;
using System.Threading.Tasks;
using System.Linq;
using System;

class Program
{
    private static DiscordSocketClient _client;

    static async Task Main(string[] args)
    {
        var config = new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent
        };

        _client = new DiscordSocketClient(config);
        _client.Log += LogAsync;
        _client.MessageReceived += MessageReceivedAsync;


        // Replace with your actual bot token (use User Secrets or .env for production)
        string token = "";

        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        // Keep the console app running indefinitely
        await Task.Delay(-1);
    }

    private static Task LogAsync(LogMessage log)
    {
        Console.WriteLine(log.ToString());
        return Task.CompletedTask;
    }

    private static async Task MessageReceivedAsync(SocketMessage message)
    {
        if (message.Author.IsBot) return;

        if (!message.Content.StartsWith("!")) return;

        if (message.Content == "!ping")
        {
            Console.WriteLine("Command Ping received.");
            await message.Channel.SendMessageAsync("Pong!");
        }
        else if (message.Content == "!test")
        {
            Console.WriteLine("Command Test Recieved.");
            await message.Channel.SendMessageAsync("Hello World!");
        }
        else if (message.Content == "!six")
        {
            Console.WriteLine("Command Six received.");
            await message.Channel.SendMessageAsync("seven");
        }
        else if (message.Content.StartsWith("!createrole")) {
            await RoleManagement.createRole(message);
        }
        else if (message.Content.StartsWith("!deleterole"))
        {
            // Make sure the command was sent in a server, not a DM
            if (message.Channel is SocketGuildChannel guildChannel)
            {
                if (message.Content.Length <= "!deleterole ".Length)
                {
                    await message.Channel.SendMessageAsync("Please provide a role name. Example: `!deleterole Member`");
                    Console.WriteLine("No role name provided for !deleterole command.");
                    return;
                }
                // Extract the role name typed after "!deleterole "
                string roleName = message.Content.Substring("!deleterole ".Length).Trim();
                if (string.IsNullOrWhiteSpace(roleName))
                {
                    await message.Channel.SendMessageAsync("Please provide a role name. Example: `!deleterole Member`");
                    Console.WriteLine("No role name provided for !deleterole command.");
                    return;
                }
                var roleToDelete = guildChannel.Guild.Roles.FirstOrDefault(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));
                if (roleToDelete != null)
                {
                    await roleToDelete.DeleteAsync();
                    Console.WriteLine($"Deleted role: {roleToDelete.Name}");
                    await message.Channel.SendMessageAsync($"Deleted role **{roleToDelete.Name}**!");
                }
                else
                {
                    await message.Channel.SendMessageAsync($"Role **{roleName}** not found.");
                    Console.WriteLine($"Role {roleName} not found for deletion.");
                }
            }
            else
            {
                await message.Channel.SendMessageAsync("You can only delete roles inside a server.");
            }
        }
        else
        {
            Console.WriteLine("Unknown command received.");
            await message.Channel.SendMessageAsync("Unknown command.");
        }
    }
}