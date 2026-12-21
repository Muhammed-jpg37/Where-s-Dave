# AI-assisted: written with Codex: script that synthesizes the short sound effects; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
"""Build the original temporary effects and three music loops using the Python standard library."""
from array import array
from math import exp, pi, sin
from pathlib import Path
from random import Random
import wave

RATE = 22050
# Since 21.12.2026 steps, meow, ambience and music are CC0 recordings (Docs/credits.md):
# running this again would overwrite them.
ROOT = Path(__file__).resolve().parents[1] / "Assets/_Project/Resources/Audio"
TAU = 2 * pi


def write(name, samples, peak):
    scale = peak / max(max(map(abs, samples)), 0.01)
    data = array("h", (int(sample * scale * 32767) for sample in samples))
    with wave.open(str(ROOT / (name + ".wav")), "wb") as wav:
        wav.setparams((1, 2, RATE, len(data), "NONE", "not compressed"))
        wav.writeframes(data.tobytes())


def effect(name, seconds, recipe, peak=.55):
    rng = Random(name)
    count = round(RATE * seconds)
    value = 0
    samples = []
    for i in range(count):
        t = i / RATE
        white = rng.uniform(-1, 1)
        value = .82 * value + .18 * white
        fade = min(1, t / .003, (seconds - t) / .018)
        samples.append(fade * recipe(t, white, value))
    write(name, samples, peak)


def tone(t, frequency, decay=9):
    if t < 0:
        return 0
    return sin(TAU * frequency * t) * exp(-decay * t) * min(1, t / .012)


def riff(t, pitches, spacing=.10, decay=8):
    return sum(tone(t-i*spacing, note, decay) for i, note in enumerate(pitches))


def music(name, bpm, brighter, chords):
    beat = 60 / bpm
    length = round(RATE * beat * 4 * len(chords))
    samples = [0.0] * length

    def pluck(at, pitch, gain, bass=False):
        note = 440 * 2 ** ((pitch - 69) / 12)
        for i in range(round(RATE * (1.65 if bass else 1.23))):
            t = i / RATE
            fundamental = sin(TAU*note*t)
            overtones = .32*sin(TAU*note*2.002*t)*exp(-t*3)+.13*sin(TAU*note*3.007*t)*exp(-t*8)
            envelope = min(1,t/.012)*exp(-t*(3.9 if bass else 5.8))
            samples[(round(at*RATE)+i) % length] += gain*envelope*(fundamental+overtones)

    pattern = (0,1,2,1,0,2,1,2)
    for bar, chord in enumerate(chords):
        start = 4*bar*beat
        pluck(start,chord[0]-12,.8,True)
        pluck(start+2*beat,chord[2]-12,.44,True)
        for step,index in enumerate(pattern):
            pluck(start+beat*(step*.5+.03*(step%2)),chord[index],.30 if step%2 else .43)
        if brighter or bar%2==0:
            pluck(start+1.5*beat,chord[2]+12,.21)
        if bar%2==1:
            pluck(start+3*beat,chord[1]+12,.26)
    write(name,samples,.54)


def main():
    ROOT.mkdir(parents=True, exist_ok=True)
    effect("GrassStep",.20,lambda t,n,l: (l*1.1+n*.10)*exp(-t*17)+.16*tone(t,78,31))
    effect("PavedStep",.16,lambda t,n,l: (.26*n+.35*l)*exp(-t*37)+.42*tone(t,106,44))
    effect("Clue",.44,lambda t,n,l: riff(t,[659,880,1175],.065,10))
    effect("Paper",.33,lambda t,n,l: (n-l)*.35*sin(pi*t/.33)**2+.3*l*exp(-t*11))
    effect("Bowl",.40,lambda t,n,l: riff(t,[580,911,1282],.018,15)+l*exp(-30*t))
    effect("Wrong",.31,lambda t,n,l: .6*tone(t,165,8)+.26*tone(t,247,11))
    effect("EveningBell",1.3,lambda t,n,l: riff(t,[392,523,659],.22,3.5))
    effect("Delivery",1.35,lambda t,n,l: riff(t,[523,659,784,1047],.13,5))
    effect("Sunset",.86,lambda t,n,l: riff(t,[494,392,330],.15,5))
    effect("Click",.075,lambda t,n,l: .12*n*exp(-t*85)+tone(t,740,50),.42)
    effect("Collar",.55,lambda t,n,l: riff(t,[1660,2190,1620],.05,12),.45)
    effect("Meow",.65,lambda t,n,l: sin(pi*min(1,t/.63))**1.7 *
           (.65*sin(TAU*(550*t+270*t*t-580*t*t*t)) +
            .26*sin(TAU*(1100*t+540*t*t-1160*t*t*t))+.12*l),.50)

    def ambience(t, white, low):
        wind = low*(.22+.12*sin(TAU*t/12))+.025*white
        for at, frequency in ((1.7,2900),(1.96,2400),(5.3,3100),(8.1,2600),(8.34,3200)):
            phase=t-at
            if 0 < phase < .14:
                wind+=.18*sin(pi*phase/.14)**2*sin(TAU*(frequency*phase-2200*phase*phase))
        return wind

    effect("ParkAmbience",12,ambience,.46)
    music("Morning",92,True,[(60,64,67),(55,59,67),(57,60,64),(53,57,60)]*2)
    music("Evening",79,False,[(57,60,64),(53,57,60),(60,64,67),(55,59,62)]*2)
    music("FinalMinute",103,True,[(62,65,69),(57,60,64),(53,57,60),(55,59,62)]*2)


if __name__ == "__main__":
    main()
