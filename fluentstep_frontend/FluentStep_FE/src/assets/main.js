if (window.tailwind) window.tailwind.config = {
    darkMode: "class",
    theme: {
        extend: {
            colors: {
                "primary": "#0071F9",
                "primary-hover": "#005AD0",
                "navy": "#0A2540",
                "secondary": "#6366F1",
                "accent": "#F59E0B",
                "success": "#10B981",
                "background-light": "#F5F8FC",
                "background-dark": "#0F172A",
                "text-color": "#0A2540",
                "text-color-dark": "#F8FAFC",
                "card-light": "#FFFFFF",
                "card-dark": "#1E293B",
                "border-light": "#E6ECF5",
                "border-dark": "#334155"
            },
            fontFamily: {
                "display": ["'Be Vietnam Pro'", "Inter", "sans-serif"]
            },
            borderRadius: {
                "DEFAULT": "0.5rem",
                "lg": "0.75rem",
                "xl": "1rem",
                "2xl": "1.25rem",
                "3xl": "1.5rem",
                "full": "9999px"
            },
            boxShadow: {
                "soft": "0 10px 30px -10px rgba(10, 37, 64, 0.08)",
                "card": "0 4px 20px -2px rgba(10, 37, 64, 0.06)",
                "glow": "0 12px 32px -8px rgba(0, 113, 249, 0.35)"
            }
        },
    },
};
