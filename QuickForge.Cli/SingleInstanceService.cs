using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace QuickForge.Cli
{
    public class SingleInstanceService
    {
        private const string PipeName = "QuickForgeActionsPipe";
        private const int ConnectTimeoutMs = 200;
        private const int CollectionWindowMs = 500;

        public static async Task<bool> TrySendToExistingInstance(string[] args)
        {
            try
            {
                using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);
                await client.ConnectAsync(ConnectTimeoutMs);

                using var writer = new StreamWriter(client);
                string json = JsonSerializer.Serialize(args);
                await writer.WriteLineAsync(json);
                return true; // Sent successfully
            }
            catch (TimeoutException)
            {
                return false; // No server found
            }
            catch (Exception)
            {
                return false; // Other error, assume we should be server
            }
        }

        public static async Task RunServer(string[] initialArgs, Func<List<string[]>, Task> action)
        {
            var collectedArgs = new List<string[]> { initialArgs };
            var cts = new CancellationTokenSource();

            // Start listening for other instances
            var listenerTask = Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    try
                    {
                        using var server = new NamedPipeServerStream(PipeName, PipeDirection.In, NamedPipeServerStream.MaxAllowedServerInstances, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
                        
                        // Wait for connection or cancellation
                        try 
                        {
                            await server.WaitForConnectionAsync(cts.Token);
                        }
                        catch (OperationCanceledException) 
                        { 
                            break; 
                        }

                        using var reader = new StreamReader(server);
                        string? line = await reader.ReadLineAsync();
                        if (line != null)
                        {
                            var args = JsonSerializer.Deserialize<string[]>(line);
                            if (args != null)
                            {
                                lock (collectedArgs)
                                {
                                    collectedArgs.Add(args);
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Ignore errors in listener loop to keep server alive
                    }
                }
            });

            // Wait for the collection window (e.g., 500ms) to allow other processes to connect
            await Task.Delay(CollectionWindowMs);
            
            // Stop listening
            cts.Cancel();
            try { await listenerTask; } catch { }

            // Execute the action with all collected arguments
            await action(collectedArgs);
        }
    }
}
