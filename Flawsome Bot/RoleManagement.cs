using Discord;
using Discord.WebSocket;
using System;
using System.Security.Cryptography.X509Certificates;
using Flawsome_Bot;
using System.Threading.Tasks;

// This is all a test to see that everything is working. It contains many issues which I will fix later.
public class RoleManagement {

    public static async Task createRole(SocketMessage message)
    {
        if (message.Channel is SocketGuildChannel guildChannel)
        {
            if (message.Content.Length <= "!createrole ".Length)
            {
                await message.Channel.SendMessageAsync("Please provide a role name. Example: `!createrole Member`");
                Console.WriteLine("No role name provided for !createrole command.");
                return;
            }
            // Extract the role name typed after "!createrole "
            string roleName = message.Content.Substring("!createrole ".Length).Trim();

            if (string.IsNullOrWhiteSpace(roleName))
            {
                await message.Channel.SendMessageAsync("Please provide a role name. Example: `!createrole Member`");
                Console.WriteLine("No role name provided for !createrole command.");
                return;
            }

            var newRole = await guildChannel.Guild.CreateRoleAsync(roleName);
            Console.WriteLine($"Created role: {newRole.Name}");
            await message.Channel.SendMessageAsync($"Created role **{newRole.Name}**!");
        }
        else
        {
            await message.Channel.SendMessageAsync("You can only create roles inside a server.");
        }
    }
}  
