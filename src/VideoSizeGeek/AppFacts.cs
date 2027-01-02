using TechyGeeksHome.Common;

namespace VideoSizeGeek;

/// <summary>
/// Everything the shared About window and update check need to know about this app. One place,
/// so the wording here and the wording on the product page can be kept in step.
/// </summary>
internal static class AppFacts
{
    public static readonly AppInfo Info = new()
    {
        Name = "VideoSizeGeek",
        Tagline = "Fits a video into a size limit, exactly",
        Description =
            "Pick a video and a target, Discord's 10 MB, Gmail's 25 MB, WhatsApp's 16 MB or a " +
            "size of your own, and VideoSizeGeek works out the bitrate that fits it and re-encodes a " +
            "copy. Two passes, so the size lands where it is told rather than roughly near it. " +
            "If the target is too small for the clip to look right, it says so before it starts, " +
            "not after. Runs on your own machine, on ffmpeg, which you install once yourself.",
        GitHubOwner = "techygeekshome",
        GitHubRepo = "VideoSizeGeek",
        ProductUrl = "https://techygeekshome.info/videosizegeek/",
        IconUri = "avares://VideoSizeGeek/Assets/videosizegeek.png",
        LicenceLine = "Free to use, including at work. GPL-3.0. No paid tier, ever.",
        Guides = new[]
        {
            new Guide("Find a video in a Discord channel", "https://techygeekshome.info/how-to-search-for-a-video-in-a-discord-channel/"),
            new Guide("Convert MKV to MP4", "https://techygeekshome.info/convert-mkv-to-mp4/"),
            new Guide("Post videos to Instagram from a PC", "https://techygeekshome.info/how-to-post-photos-and-videos-to-instagram-from-a-desktop-browser-2026/"),
            new Guide("Speed up or slow down web videos", "https://techygeekshome.info/speedgeek-free-video-speed-controller/"),
            new Guide("Turn photos into a vertical video", "https://techygeekshome.info/reelgeek-free-photo-to-vertical-video-windows/")
        },
        Credits = new[]
        {
            new Credit("ffmpeg", "GPL-2.0-or-later (as built for the -gpl variant)", "https://ffmpeg.org"),
            new Credit("Avalonia", "MIT", "https://avaloniaui.net")
        }
    };
}
