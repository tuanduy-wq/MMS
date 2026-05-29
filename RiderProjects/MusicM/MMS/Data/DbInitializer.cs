using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Configuration;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using MMS.Data;
using MMS.Models;

namespace MMS.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context, IConfiguration configuration)
    {
        context.Database.EnsureCreated();
        if (context.Songs.Any())
        {
            return; 
        }
        var account = new Account(
            configuration["CloudinarySettings:CloudName"],
            configuration["CloudinarySettings:ApiKey"],
            configuration["CloudinarySettings:ApiSecret"]
        );
        var cloudinary = new Cloudinary(account);
        var singers = new List<Singer>
        {
            new() { Name = "Adele", Biography = "<p>English soul vocalist.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" },
            new() { Name = "Bruno Mars", Biography = "<p>American showman extraordinary.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" },
            new() { Name = "The Weeknd", Biography = "<p>Canadian dark R&B artist.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" },
            new() { Name = "Taylor Swift", Biography = "<p>Global pop phenomenon.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" },
            new() { Name = "Ed Sheeran", Biography = "<p>Acoustic master loop songwriter.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" }
        };
        context.Singers.AddRange(singers);
        context.SaveChanges();
        var composers = new List<Composer>
        {
            new() { Name = "Max Martin", Biography = "<p>Legendary Swedish pop producer.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" },
            new() { Name = "Hans Zimmer", Biography = "<p>German cinematic orchestrator.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" },
            new() { Name = "Quincy Jones", Biography = "<p>Iconic arrangement mastermind.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" },
            new() { Name = "Ryan Tedder", Biography = "<p>Pop hitmaker generator.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" },
            new() { Name = "Finneas O'Connell", Biography = "<p>Innovative indie producer.</p>", ImageUrl = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg" }
        };
        context.Composers.AddRange(composers);
        context.SaveChanges();
        string[] cloudinaryUploadedUrls = new string[5];
        
        for (int c = 1; c <= 5; c++)
        {
            string localFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", $"cover_{c}.jpg");
            
            if (File.Exists(localFilePath))
            {
                using var stream = File.OpenRead(localFilePath);
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription($"seed_cover_{c}", stream),
                    Folder = "mms_seeded_covers",
                    Transformation = new Transformation().Width(400).Height(400).Crop("fill")
                };
                
                var uploadResult = cloudinary.Upload(uploadParams);
                if (uploadResult.SecureUrl != null)
                {
                    cloudinaryUploadedUrls[c - 1] = uploadResult.SecureUrl.ToString();
                }
            }
            
            if (string.IsNullOrEmpty(cloudinaryUploadedUrls[c - 1]))
            {
                cloudinaryUploadedUrls[c - 1] = "https://res.cloudinary.com/dylt56cwy/image/upload/samples/animals/reindeer.jpg";
            }
        }
        var songs = new List<Song>();
        string[] genres = { "Pop Rock Symphony", "Synthwave Retro Beats", "Soul Acoustic Anthem", "Midnight R&B Vibe" };
        
        for (int i = 1; i <= 50; i++)
        {
            var assignedSinger = singers[(i % singers.Count)];
            var assignedComposer = composers[(i % composers.Count)];
            var selectedGenre = genres[(i % genres.Length)];

            songs.Add(new Song
            {
                Title = $"Track Blueprint No. {(i < 10 ? "0" + i : i)} - {selectedGenre}",
                Lyrics = $"<h2>Official Lyrics Sheet - Track {i}</h2><p>Sample HTML lyrics layout config metrics.</p>",
                ThumbnailUrl = cloudinaryUploadedUrls[i % 5],

                Mp3Link = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-1.mp3",
                ReleaseDate = DateTime.Now.AddDays(-i * 15),
                CreatedAt = DateTime.Now.AddDays(-i),
                UpdatedAt = DateTime.Now,
                SingerId = assignedSinger.Id,
                ComposerId = assignedComposer.Id,
                Status = 1
            });
        }

        context.Songs.AddRange(songs);
        context.SaveChanges();
    }
}