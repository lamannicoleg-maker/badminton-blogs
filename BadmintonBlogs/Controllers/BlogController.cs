using BadmintonBlogs.Models;
using Microsoft.AspNetCore.Mvc;

namespace BadmintonBlogs.Controllers
{
    public class BlogController : Controller
    {


        private static readonly List<Post> _posts = new List<Post>
            {
                new Post
                {
                    Id = 1,
                    Title = "Getting Started with Badminton: A Beginner's Guide",
                    Author = "Maria Santos",
                    Content = "Badminton is a fast-paced racquet sport that combines agility, strategy, and precision. " +
                               "Whether you're playing casually in the backyard or competing in a local league, understanding " +
                               "the basics is essential for enjoyment and improvement. Start with the proper grip: the forehand " +
                               "grip resembles shaking hands with the racket, while the backhand grip rotates the thumb along " +
                               "the wider side of the handle for better leverage. Footwork is equally critical—practice the " +
                               "split-step (a small hop as your opponent strikes) to stay ready, and master the chasse step " +
                               "for efficient lateral movement. Serving rules differ between singles and doubles: in singles, " +
                               "you serve from the right court when your score is even, while doubles uses a more complex " +
                               "rotation system. Court dimensions measure 44 feet long by 17 feet wide for singles, expanding " +
                               "to 20 feet wide for doubles. Remember, consistency beats power early on—focus on keeping the " +
                               "shuttle in play before attempting aggressive smashes. With regular practice and patience, " +
                               "you'll develop the muscle memory and confidence to rally longer and enjoy the game even more."
                },
                new Post
                {
                    Id = 2,
                    Title = "Choosing the Right Badminton Racket and Shuttlecocks",
                    Author = "Juan Dela Cruz",
                    Content = "Selecting the proper equipment can significantly impact your badminton performance, comfort, " +
                               "and long-term development. Rackets are categorized by weight (U=95-100g, 2U=90-94g, 3U=85-89g, " +
                               "4U=80-84g, 5U=75-79g), balance point (head-heavy for power, head-light for speed, even-balanced " +
                               "for versatility), and shaft flexibility (stiff for advanced players who generate their own power, " +
                               "flexible for beginners needing help with repulsion). String tension also matters: lower tensions " +
                               "(18-22 lbs) offer a larger sweet spot and more power, while higher tensions (24-30+ lbs) provide " +
                               "better control and feel but require precise technique. When it comes to shuttlecocks, feather " +
                               "shuttles (made from goose or duck feathers) offer superior flight stability and are used in " +
                               "professional play, but they're fragile and expensive. Synthetic nylon shuttles are durable, " +
                               "weather-resistant, and ideal for recreational play or outdoor courts. Consider your playing " +
                               "environment: indoor clubs favor feather shuttles, while community centers often use nylon. " +
                               "Don't forget accessories! Grip tape enhances comfort and sweat absorption, while a quality bag " +
                               "protects your gear. Invest in equipment that matches your current skill level but allows room " +
                               "to grow—your future self will thank you during those intense rally exchanges."
                },
                new Post
                {
                    Id = 3,
                    Title = "Mastering Badminton Footwork and Shot Techniques",
                    Author = "Ana Reyes",
                    Content = "Efficient footwork is the invisible foundation of great badminton play—it's what allows elite " +
                               "players to reach seemingly impossible shots while maintaining balance and power. Start with the " +
                               "ready position: knees slightly bent, racket up at chest height, weight on the balls of your feet. " +
                               "The split-step—a small, timed hop as your opponent contacts the shuttle—primes your muscles for " +
                               "explosive movement in any direction. Practice the six-corner footwork drill: move to the front-left, " +
                               "front-right, mid-left, mid-right, back-left, and back-right corners of the court, always returning " +
                               "to center. For shots, master the clear (high, deep shot to push opponent back), drop shot (soft " +
                               "shot just over the net), smash (powerful downward shot), and net kill (aggressive finish at the " +
                               "net). Each shot requires subtle wrist adjustments: a clear uses a full arm swing with late wrist " +
                               "snap, while a drop shot relies on deception and minimal follow-through. Shadow badminton—practicing " +
                               "movements and swings without a shuttle—is invaluable for building muscle memory. Record yourself " +
                               "to identify inefficiencies, and incorporate ladder drills or cone exercises to improve agility. " +
                               "Remember, footwork isn't just about speed; it's about economy of motion. Every extra step wastes " +
                               "energy and delays your recovery. With deliberate practice, your movement will become fluid, " +
                               "allowing you to focus on strategy rather than scrambling."
                },
                new Post
                {
                    Id = 4,
                    Title = "Badminton Training Drills to Elevate Your Game",
                    Author = "Carlos Mendoza",
                    Content = "Structured drills transform casual players into confident competitors by building consistency, " +
                               "reaction time, and tactical awareness. Start with multi-shuttle feeding drills: have a partner " +
                               "or coach rapidly feed shuttles to different court areas while you practice specific returns—forehand " +
                               "clears to the backline, net shots to the front corners, or defensive lifts under pressure. The " +
                               "'around-the-world' drill challenges you to hit a shuttle to each corner of the court in sequence, " +
                               "improving accuracy and footwork coordination. For reaction speed, try the 'wall rally' drill: hit " +
                               "the shuttle against a wall continuously, varying height and angle to simulate unpredictable returns. " +
                               "Doubles players benefit from rotation drills: practice switching positions after each shot to build " +
                               "chemistry and court coverage instincts. Don't neglect physical conditioning—incorporate interval " +
                               "sprints (mimicking rally bursts), lateral shuffles, and core exercises to support powerful strokes " +
                               "and injury prevention. Mental rehearsal is equally important: visualize successful shots and " +
                               "strategies before matches. Track your progress by recording drill success rates or timing your " +
                               "recovery between shots. Consistency in training beats occasional intensity; even 20 minutes of " +
                               "focused drills three times a week yields measurable improvement. Remember, drills aren't just " +
                               "repetition—they're deliberate practice with purpose. Set specific goals for each session: 'Today " +
                               "I'll land 8 out of 10 drop shots in the front service line.' With patience and structure, your " +
                               "skills will compound, turning effort into effortless execution on match day."
                },
                new Post
                {
                    Id = 5,
                    Title = "Nutrition and Recovery for Badminton Athletes",
                    Author = "Elena Torres",
                    Content = "Peak badminton performance extends beyond the court—it's fueled by smart nutrition and intentional " +
                               "recovery. Before play, prioritize complex carbohydrates (oatmeal, whole-grain toast) paired with " +
                               "moderate protein (Greek yogurt, eggs) 2-3 hours prior to match time for sustained energy. Hydration " +
                               "is critical: sip water throughout the day, and consider electrolyte drinks during intense sessions " +
                               "lasting over 60 minutes. During play, quick-digesting carbs like bananas or energy gels can maintain " +
                               "blood sugar levels during long tournaments. Post-match, the 30-minute 'anabolic window' is ideal for " +
                               "recovery: combine protein (20-30g) with carbs (3:1 ratio) to repair muscle and replenish glycogen— " +
                               "think chocolate milk, a protein smoothie with fruit, or chicken with rice. Sleep is your most powerful " +
                               "recovery tool: aim for 7-9 hours nightly to support hormone regulation, memory consolidation of skills, " +
                               "and immune function. Active recovery—light walking, stretching, or foam rolling—reduces soreness and " +
                               "improves flexibility. Listen to your body: persistent fatigue, irritability, or performance plateaus " +
                               "may signal overtraining. Incorporate rest days and periodize your training with lighter weeks every " +
                               "4-6 weeks. Don't overlook micronutrients: iron supports oxygen transport (crucial for endurance), " +
                               "calcium and vitamin D strengthen bones for explosive jumps, and antioxidants (berries, leafy greens) " +
                               "combat exercise-induced inflammation. Small, consistent choices compound: packing healthy snacks, " +
                               "preparing meals ahead, and prioritizing sleep create a foundation that lets your hard work on the " +
                               "court truly shine. Your body is your most important piece of equipment—treat it with respect."
                },
                new Post
                {
                    Id = 6,
                    Title = "Doubles Strategy: Communication, Positioning, and Winning Tactics",
                    Author = "Rafael Lim",
                    Content = "Badminton doubles is a dynamic chess match played at lightning speed, where teamwork and tactical " +
                               "intelligence often outweigh raw power. Successful pairs master three pillars: communication, " +
                               "positioning, and shot selection. Verbal cues ('mine!', 'yours!', 'switch!') prevent collisions and " +
                               "ensure coverage, while non-verbal signals (eye contact, racket taps) maintain rhythm during fast " +
                               "rallies. Positioning follows the 'attack front, defense back' principle: when attacking, stand side-by-side " +
                               "near the service line to cover net kills and drives; when defending, adopt a front-back formation to " +
                               "handle smashes and lifts. The 'rotation system' allows seamless transitions between these formations " +
                               "based on shot outcome. Shot selection is about creating pressure: use flat, fast drives to force errors, " +
                               "soft net shots to draw opponents forward, and well-placed smashes to open the court. Avoid predictable " +
                               "patterns—mix up your targets to keep opponents guessing. Serve short in doubles to limit attacking " +
                               "opportunities, and vary your returns to disrupt rhythm. When receiving, aim returns low and central to " +
                               "neutralize the server's advantage. Mental synergy matters too: celebrate partners' wins, stay positive " +
                               "after errors, and debrief matches constructively. Watch professional doubles matches to study elite " +
                               "pairs like Gideon/Sukamuljo or Matsumoto/Nagahara—their anticipation and unspoken understanding are " +
                               "aspirational models. Practice scenario-based drills: 'What if we're down 19-20?' or 'How do we handle " +
                               "a strong smasher?' Preparation builds confidence. Remember, doubles isn't two individuals playing " +
                               "alongside each other—it's a unified system where trust, adaptability, and shared strategy create " +
                               "something greater than the sum of its parts. Find a compatible partner, communicate openly, and enjoy " +
                               "the unique thrill of synchronized competition."
                },
                new Post
                {
                    Id = 7,
                    Title = "Preventing Common Badminton Injuries: A Proactive Approach",
                    Author = "Dr. Sofia Nguyen",
                    Content = "Badminton's explosive movements—lunges, jumps, rapid direction changes—place significant demands on " +
                               "the body, making injury prevention essential for long-term enjoyment and performance. Common issues " +
                               "include ankle sprains (from landing awkwardly), knee strain (from repetitive lunges), shoulder " +
                               "impingement (from overhead strokes), and tennis elbow (from improper grip or technique). Prevention " +
                               "starts with preparation: always warm up dynamically for 10-15 minutes before play—leg swings, arm " +
                               "circles, high knees, and light shadow badminton increase blood flow and joint mobility. Cool down " +
                               "with static stretching to maintain flexibility. Strength training 2x/week focusing on legs (squats, " +
                               "lunges), core (planks, Russian twists), and shoulders (rotator cuff exercises) builds resilience. " +
                               "Proper footwear is non-negotiable: badminton-specific shoes offer lateral support and gum rubber " +
                               "soles for court grip—never use running shoes, which lack side-to-side stability. Technique matters: " +
                               "ensure your coach emphasizes using your whole body for power (not just arm) to reduce joint stress. " +
                               "Listen to early warning signs: persistent pain, swelling, or reduced range of motion warrant rest " +
                               "and professional evaluation. Don't 'play through' sharp pain—this risks chronic issues. Incorporate " +
                               "rest days and cross-training (swimming, cycling) to avoid overuse. For existing minor issues, RICE " +
                               "(Rest, Ice, Compression, Elevation) helps acute management, but consult a sports physiotherapist " +
                               "for personalized rehab. Prevention isn't restrictive—it's empowering. By investing time in " +
                               "prehabilitation, you protect your ability to play the sport you love for years to come. Your future " +
                               "self will thank you for every warm-up, every strength session, and every wise decision to rest when " +
                               "needed. Stay smart, stay strong, and stay on the court."
                }
            };



        //GET: /Blog
        public IActionResult Index()
        {
            return View(_posts);
        }

        public IActionResult Details(int id)
        {
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);

        }

        public IActionResult Error(int code)
        {
            if (code == 404)
                return View("Error404");

            return View("Error");
        }


    }
}