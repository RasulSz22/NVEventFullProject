export function Art({ kind }: { kind: number }) {
  const k = kind % 3;
  return (
    <svg
      className={"art tone" + k}
      viewBox="0 0 400 200"
      preserveAspectRatio="xMidYMid slice"
      aria-hidden="true"
    >
      {k === 0 ? (
        <>
          {Array.from({ length: 34 }, (_, i) => (
            <ellipse
              key={i}
              cx={210 + i * 2}
              cy="104"
              rx="150"
              ry={26 + i}
              transform={"rotate(" + (i * 5 + 30) + " 210 100)"}
            />
          ))}
        </>
      ) : k === 1 ? (
        Array.from({ length: 14 }, (_, i) => (
          <rect
            key={i}
            x={75 + i * 8}
            y={-85 + i * 11}
            width="155"
            height="190"
            rx="24"
            transform="rotate(36 200 100)"
            fill={i % 2 ? "#ffd453" : "#3c2d84"}
            stroke="none"
          />
        ))
      ) : (
        Array.from({ length: 23 }, (_, i) => (
          <path
            key={i}
            d={"M " + (i * 15 - 160) + " 240 q 210 -420 310 -120 t 240 -200"}
            strokeWidth="7"
          />
        ))
      )}
    </svg>
  );
}
export function Wave() {
  return (
    <svg
      className="wave"
      viewBox="0 0 700 330"
      preserveAspectRatio="xMidYMid slice"
      aria-hidden="true"
    >
      <circle cx="432" cy="145" r="103" fill="#ffdb62" />
      {Array.from({ length: 54 }, (_, i) => (
        <path
          key={i}
          fill="none"
          stroke={i < 19 ? "#9dbaff" : "#d0edff"}
          strokeWidth="1.6"
          d={
            "M-20 " +
            (365 + i * 2) +
            " C 180 " +
            (357 - i * 6) +
            " 208 " +
            (-110 + i * 5) +
            " 372 " +
            (119 + i * 4) +
            " S 630 " +
            (168 + i * 6) +
            " 760 " +
            (-112 + i * 4)
          }
        />
      ))}
    </svg>
  );
}
